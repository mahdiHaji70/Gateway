using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument
{
    public class ValidateStoreExitDocumentCommandHandler
        : StoreExitDocumentHandlerBase, IRequestHandler<ValidateStoreExitDocumentCommand>
    {
        private readonly IStoreExitDocumentRepository _documentRepository;
        private readonly IStoreReceiptOperationRepository _operationRepository;
        private readonly IOperationTypeRepository _operationTypeRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ValidateStoreExitDocumentCommandHandler(
            IStoreExitDocumentRepository documentRepository,
            IStoreReceiptOperationRepository operationRepository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository,
            IOperationTypeRepository operationTypeRepository,
            IServiceRepository serviceRepository,
            IUnitOfWork unitOfWork)
            : base(currentUserService, userTerminalRepository)
        {
            _documentRepository = documentRepository;
            _operationRepository = operationRepository;
            _operationTypeRepository = operationTypeRepository;
            _serviceRepository = serviceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ValidateStoreExitDocumentCommand request, CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var document = await _documentRepository.GetForValidationAsync(request.StoreExitDocumentId, cancellationToken)
                ?? throw new NotFoundException("Store exit document");

            EnsureReceiptBelongsToTerminal(
                document.StoreReceiptHead?.TerminalCode, terminalCode);

            if (document.StoreExitDocumentState.Code != StoreExitDocumentStateCode.Issued.ToString())
                throw new DomainValidationException("Only issued store exit documents can be validated.");
            if (document.IpasDeliveryId.HasValue && document.IpasDeliveryId != Guid.Empty)
                throw new DomainValidationException("A store exit document already sent to IPAS cannot be validated again.");
            var capacities = await _operationRepository.GetDischargeOperationsForExitAsync(
                document.StoreReceiptHeadId, terminalCode, cancellationToken);
            if (capacities.Count == 0)
                throw new NotFoundException($"Discharge operations for store receipt '{document.StoreReceiptHeadId}'");

            var isBulk = document.StoreReceiptHead!.CargoTypeId == CargoTypes.Bulk;
            var allocations = request.ParentOperationId.HasValue
                ? AllocateSelectedParent(
                    capacities,
                    request.ParentOperationId.Value,
                    isBulk,
                    request.PackNb,
                    request.Weight)
                : isBulk
                    ? AllocateBulkExit(capacities, request.PackNb, request.Weight)
                    : AllocateCountableExit(capacities, request.PackNb, request.Weight);

            var operationTypeCode = OperationTypeCode.EFS.ToString();
            var operationType = (await _operationTypeRepository.GetByCodesAsync(
                [operationTypeCode], cancellationToken)).FirstOrDefault()
                ?? throw new NotFoundException($"Operation type with code '{operationTypeCode}'");

            var serviceCode = ServiceCode.STRG.ToString();
            var service = (await _serviceRepository.GetByCodesAsync(
                [serviceCode], cancellationToken)).FirstOrDefault()
                ?? throw new NotFoundException($"Service with code '{serviceCode}'");

            var operations = allocations.Select(allocation =>
            {
                var parent = allocation.Capacity.DischargeOperation;
                var operation = new StoreReceiptOperation(
                    parentId: parent.Id,
                    storeReceiptHeadId: document.StoreReceiptHeadId,
                    storeReceiptContainerId: parent.StoreReceiptContainerId,
                    operationTypeId: operationType.Id,
                    serviceId: service.Id,
                    storeId: parent.StoreId,
                    date: document.IssueDate,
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
                    storeReceiptGoodId: parent.StoreReceiptGoodId,
                    width: parent.Width,
                    height: parent.Height,
                    length: parent.Length);
                document.AddOperation(operation);
                return operation;
            }).ToList();

            await _operationRepository.InsertRangeAsync(operations);

            var validatedStateId = await _documentRepository.GetStateIdByCodeAsync(
                StoreExitDocumentStateCode.Validated.ToString(), cancellationToken)
                ?? throw new NotFoundException("Store exit document state 'Validated'");
            document.MarkValidated(validatedStateId);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static List<ExitAllocation> AllocateSelectedParent(
            IReadOnlyList<StoreExitDischargeCapacity> capacities,
            Guid parentOperationId,
            bool isBulk,
            long requestedPackNb,
            decimal requestedWeight)
        {
            var selectedCapacity = capacities.FirstOrDefault(
                capacity => capacity.DischargeOperation.Id == parentOperationId);
            if (selectedCapacity is null)
                throw new DomainValidationException(
                    "The selected discharge operation is not available for this store receipt.");

            return isBulk
                ? AllocateBulkExit([selectedCapacity], requestedPackNb, requestedWeight)
                : AllocateCountableExit([selectedCapacity], requestedPackNb, requestedWeight);
        }

        private static List<ExitAllocation> AllocateBulkExit(
            IReadOnlyList<StoreExitDischargeCapacity> capacities,
            long requestedPackNb,
            decimal requestedWeight)
        {
            if (requestedPackNb != 0)
                throw new DomainValidationException("Bulk store exits must be entered by weight only; PackNb must be zero.");

            var allocations = new List<ExitAllocation>();
            var remainingWeight = requestedWeight;

            foreach (var capacity in capacities)
            {
                var availableWeight = Math.Max(0,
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
                throw new DomainValidationException("The requested exit weight exceeds the remaining discharged bulk cargo.");

            return allocations;
        }

        private static List<ExitAllocation> AllocateCountableExit(
            IReadOnlyList<StoreExitDischargeCapacity> capacities,
            long requestedPackNb,
            decimal requestedWeight)
        {
            if (requestedPackNb <= 0)
                throw new DomainValidationException("PackNb must be greater than zero for countable cargo.");

            var requestedUnitWeight = requestedWeight / requestedPackNb;
            var matchingCapacities = capacities
                .Where(capacity => GetUnitWeight(capacity.DischargeOperation) == requestedUnitWeight)
                .ToList();
            if (matchingCapacities.Count == 0)
                throw new DomainValidationException("No discharge operation has the same unit weight as the requested store exit.");

            var allocations = new List<ExitAllocation>();
            var remainingPackNb = requestedPackNb;
            var remainingWeight = requestedWeight;

            foreach (var capacity in matchingCapacities)
            {
                var discharge = capacity.DischargeOperation;
                var availablePackNb = Math.Max(0, discharge.PackNb - capacity.PreviouslyExitedPackNb);
                var availableWeight = Math.Max(0, discharge.Weight - capacity.PreviouslyExitedWeight);
                var packCapacityByWeight = decimal.Floor(availableWeight / requestedUnitWeight);
                var allocatedPackNb = (long)Math.Min(remainingPackNb,
                    Math.Min(availablePackNb, packCapacityByWeight));
                if (allocatedPackNb <= 0)
                    continue;

                var allocatedWeight = allocatedPackNb == remainingPackNb
                    ? remainingWeight
                    : allocatedPackNb * requestedUnitWeight;
                allocations.Add(new ExitAllocation(capacity, allocatedPackNb, allocatedWeight, requestedUnitWeight));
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

        private static decimal GetUnitWeight(StoreReceiptOperation operation)
        {
            if (operation.UnitWeight > 0)
                return operation.UnitWeight;

            return operation.PackNb > 0 ? operation.Weight / operation.PackNb : 0;
        }

        private sealed record ExitAllocation(
            StoreExitDischargeCapacity Capacity,
            long PackNb,
            decimal Weight,
            decimal UnitWeight);
    }
}
