using MediatR;
using System.Globalization;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.CreateStoreExitDocument
{
    public class CreateStoreExitDocumentCommandHandler
        : IRequestHandler<CreateStoreExitDocumentCommand, Guid>
    {
        private readonly IStoreReceiptOperationRepository _storeReceiptOperationRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserTerminalRepository _userTerminalRepository;
        private readonly IDocumentSerialCounterRepository _serialCounterRepository;
        private readonly IOperationTypeRepository _operationTypeRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IRepository<StoreExitDocument> _storeExitDocumentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStoreExitDocumentCommandHandler(
            IStoreReceiptOperationRepository storeReceiptOperationRepository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository,
            IDocumentSerialCounterRepository serialCounterRepository,
            IOperationTypeRepository operationTypeRepository,
            IServiceRepository serviceRepository,
            IRepository<StoreExitDocument> storeExitDocumentRepository,
            IUnitOfWork unitOfWork)
        {
            _storeReceiptOperationRepository = storeReceiptOperationRepository;
            _currentUserService = currentUserService;
            _userTerminalRepository = userTerminalRepository;
            _serialCounterRepository = serialCounterRepository;
            _operationTypeRepository = operationTypeRepository;
            _serviceRepository = serviceRepository;
            _storeExitDocumentRepository = storeExitDocumentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            CreateStoreExitDocumentCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_currentUserService.NationalId))
                throw new UnauthorizedAccessException("The authenticated user has no national ID.");

            var userTerminal = await _userTerminalRepository.GetByNationalId(_currentUserService.NationalId);
            if (userTerminal?.Terminal == null || string.IsNullOrWhiteSpace(userTerminal.Terminal.Code))
                throw new NotFoundException("Terminal assigned to current user");

            var authorizedTerminalCode = userTerminal.Terminal.Code.Trim();
            if (authorizedTerminalCode.Length != 3 || authorizedTerminalCode.Any(character => !char.IsDigit(character)))
                throw new InvalidOperationException("The current user's terminal code must contain exactly three digits.");

            var dischargeCapacities = await _storeReceiptOperationRepository
                .GetDischargeOperationsForExitAsync(
                    request.StoreReceiptId,
                    authorizedTerminalCode,
                    cancellationToken);

            if (dischargeCapacities.Count == 0)
                throw new NotFoundException($"Discharge operation for store receipt '{request.StoreReceiptId}'");

            var firstDischarge = dischargeCapacities[0].DischargeOperation;
            var terminalCode = firstDischarge.StoreReceiptHead.TerminalCode.Trim();
            var isBulk = firstDischarge.StoreReceiptHead.CargoTypeId == CargoTypes.Bulk;
            var allocations = isBulk
                ? AllocateBulkExit(dischargeCapacities, request.PackNb, request.Weight)
                : AllocateCountableExit(dischargeCapacities, request.PackNb, request.Weight);

            var operationTypeCode = OperationTypeCode.EFS.ToString();
            var operationType = (await _operationTypeRepository.GetByCodesAsync(
                new[] { operationTypeCode }, cancellationToken)).FirstOrDefault();
            if (operationType == null)
                throw new NotFoundException($"Operation type with code '{operationTypeCode}'");

            var serviceCode = ServiceCode.STRG.ToString();
            var service = (await _serviceRepository.GetByCodesAsync(
                new[] { serviceCode }, cancellationToken)).FirstOrDefault();
            if (service == null)
                throw new NotFoundException($"Service with code '{serviceCode}'");

            var jalaliYear = new PersianCalendar().GetYear(request.Date);
            const DocumentSerialType serialType = DocumentSerialType.StoreExit;
            var serialPrefix = DocumentSerialTypeCode.ToCode(serialType);

            var counter = await _serialCounterRepository.GetNextCounterAsync(
                serialType,
                terminalCode,
                jalaliYear,
                cancellationToken);
            var serial = $"{serialPrefix}{terminalCode}{jalaliYear:D4}{counter.ToString(CultureInfo.InvariantCulture)}";

            var storeExitDocument = new StoreExitDocument
            {
                Serial = serial,
                VehicleNumber = request.VehicleNumber.Trim(),
                IssueDate = request.Date,
                LoadingPermitId = request.LoadingPermitId
            };

            await _storeExitDocumentRepository.InsertAsync(storeExitDocument);

            foreach (var allocation in allocations)
            {
                var parentDischarge = allocation.Capacity.DischargeOperation;
                var operation = new StoreReceiptOperation(
                    parentId: parentDischarge.Id,
                    storeReceiptHeadId: request.StoreReceiptId,
                    storeReceiptContainerId: parentDischarge.StoreReceiptContainerId,
                    operationTypeId: operationType.Id,
                    serviceId: service.Id,
                    storeId: parentDischarge.StoreId,
                    date: request.Date,
                    packNb: allocation.PackNb,
                    weight: allocation.Weight,
                    volume: 0,
                    isNonPalletized: false,
                    isDamaged: false,
                    isVoluminous: false,
                    isDangerous: false,
                    dangerousCode: string.Empty,
                    classification: string.Empty,
                    ignitionTemperature: 0,
                    ignitionTemperatureUnit: string.Empty,
                    unitWeight: allocation.UnitWeight,
                    storeReceiptGoodId: parentDischarge.StoreReceiptGoodId);
                operation.AttachToStoreExitDocument(storeExitDocument);
                await _storeReceiptOperationRepository.InsertAsync(operation);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return storeExitDocument.Id;
        }

        private static List<ExitAllocation> AllocateBulkExit(
            IReadOnlyList<StoreExitDischargeCapacity> dischargeCapacities,
            long requestedPackNb,
            decimal requestedWeight)
        {
            if (requestedPackNb != 0)
                throw new DomainValidationException("Bulk store exits must be entered by weight only; PackNb must be zero.");

            var allocations = new List<ExitAllocation>();
            var remainingWeight = requestedWeight;

            foreach (var capacity in dischargeCapacities)
            {
                var availableWeight = Math.Max(
                    0,
                    capacity.DischargeOperation.Weight - capacity.PreviouslyExitedWeight);
                var allocatedWeight = Math.Min(remainingWeight, availableWeight);

                if (allocatedWeight <= 0)
                    continue;

                allocations.Add(new ExitAllocation(capacity, 0, allocatedWeight, 0));
                remainingWeight -= allocatedWeight;

                if (remainingWeight == 0)
                    break;
            }

            if (remainingWeight > 0)
                throw new DomainValidationException(
                    "The requested exit weight exceeds the remaining discharged bulk cargo.");

            return allocations;
        }

        private static List<ExitAllocation> AllocateCountableExit(
            IReadOnlyList<StoreExitDischargeCapacity> dischargeCapacities,
            long requestedPackNb,
            decimal requestedWeight)
        {
            if (requestedPackNb <= 0)
                throw new DomainValidationException("PackNb must be greater than zero for countable cargo.");

            var requestedUnitWeight = requestedWeight / requestedPackNb;
            var matchingDischarges = dischargeCapacities
                .Where(capacity => GetUnitWeight(capacity.DischargeOperation) == requestedUnitWeight)
                .ToList();

            if (matchingDischarges.Count == 0)
                throw new DomainValidationException(
                    "No discharge operation has the same unit weight as the requested store exit.");

            var allocations = new List<ExitAllocation>();
            var remainingPackNb = requestedPackNb;
            var remainingWeight = requestedWeight;

            foreach (var capacity in matchingDischarges)
            {
                var discharge = capacity.DischargeOperation;
                var availablePackNb = Math.Max(0, discharge.PackNb - capacity.PreviouslyExitedPackNb);
                var availableWeight = Math.Max(0, discharge.Weight - capacity.PreviouslyExitedWeight);
                var packCapacityByWeight = decimal.Floor(availableWeight / requestedUnitWeight);
                var allocatedPackNb = (long)Math.Min(
                    remainingPackNb,
                    Math.Min(availablePackNb, packCapacityByWeight));

                if (allocatedPackNb <= 0)
                    continue;

                var allocatedWeight = allocatedPackNb == remainingPackNb
                    ? remainingWeight
                    : allocatedPackNb * requestedUnitWeight;

                allocations.Add(new ExitAllocation(
                    capacity,
                    allocatedPackNb,
                    allocatedWeight,
                    requestedUnitWeight));

                remainingPackNb -= allocatedPackNb;
                remainingWeight -= allocatedWeight;

                if (remainingPackNb == 0 && remainingWeight == 0)
                    break;
            }

            if (remainingPackNb > 0 || remainingWeight > 0)
                throw new DomainValidationException(
                    "The requested exit quantity exceeds the remaining capacity of discharges with the same unit weight.");

            return allocations;
        }

        private static decimal GetUnitWeight(StoreReceiptOperation dischargeOperation)
        {
            if (dischargeOperation.UnitWeight > 0)
                return dischargeOperation.UnitWeight;

            return dischargeOperation.PackNb > 0
                ? dischargeOperation.Weight / dischargeOperation.PackNb
                : 0;
        }

        private sealed record ExitAllocation(
            StoreExitDischargeCapacity Capacity,
            long PackNb,
            decimal Weight,
            decimal UnitWeight);
    }
}
