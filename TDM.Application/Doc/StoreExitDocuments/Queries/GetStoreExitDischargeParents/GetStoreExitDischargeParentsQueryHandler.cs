using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument;
using TDM.Application.Doc.StoreExitDocuments.DTOs;
using TDM.Domain.Exceptions;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDischargeParents
{
    public sealed class GetStoreExitDischargeParentsQueryHandler
        : StoreExitDocumentHandlerBase,
          IRequestHandler<GetStoreExitDischargeParentsQuery, IReadOnlyList<StoreExitDischargeParentDto>>
    {
        private readonly IStoreExitDocumentRepository _documentRepository;
        private readonly IStoreReceiptOperationRepository _operationRepository;

        public GetStoreExitDischargeParentsQueryHandler(
            IStoreExitDocumentRepository documentRepository,
            IStoreReceiptOperationRepository operationRepository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository)
            : base(currentUserService, userTerminalRepository)
        {
            _documentRepository = documentRepository;
            _operationRepository = operationRepository;
        }

        public async Task<IReadOnlyList<StoreExitDischargeParentDto>> Handle(
            GetStoreExitDischargeParentsQuery request,
            CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var document = await _documentRepository.GetForValidationAsync(
                request.StoreExitDocumentId, cancellationToken)
                ?? throw new NotFoundException("Store exit document");

            EnsureReceiptBelongsToTerminal(document.StoreReceiptHead?.TerminalCode, terminalCode);
            if (document.StoreExitDocumentState.Code != StoreExitDocumentStateCode.Issued.ToString())
                throw new DomainValidationException("Only issued store exit documents can be validated.");

            var capacities = await _operationRepository.GetDischargeOperationsForExitAsync(
                document.StoreReceiptHeadId, terminalCode, cancellationToken);
            var isBulk = document.StoreReceiptHead!.CargoTypeId == CargoTypes.Bulk;

            return capacities
                .Select(capacity => CreateAvailableParent(capacity, isBulk))
                .Where(parent => parent is not null)
                .Select(parent => parent!)
                .ToList();
        }

        private static StoreExitDischargeParentDto? CreateAvailableParent(
            StoreExitDischargeCapacity capacity,
            bool isBulk)
        {
            var operation = capacity.DischargeOperation;
            var remainingWeight = Math.Max(0m, operation.Weight - capacity.PreviouslyExitedWeight);
            var unitWeight = GetUnitWeight(operation);

            if (isBulk)
            {
                if (remainingWeight <= 0)
                    return null;

                return new StoreExitDischargeParentDto
                {
                    Id = operation.Id,
                    StoreName = operation.Store?.Name,
                    ContainerNo = operation.StoreReceiptContainer?.Container?.No,
                    CommodityName = operation.StoreReceiptGood?.Commodity?.Name,
                    Date = operation.Date,
                    RemainingWeight = remainingWeight,
                    UnitWeight = unitWeight
                };
            }

            var remainingPackNb = Math.Max(0, operation.PackNb - capacity.PreviouslyExitedPackNb);
            if (remainingPackNb == 0 || unitWeight <= 0)
                return null;

            var packCapacityByWeight = decimal.Floor(remainingWeight / unitWeight);
            if (packCapacityByWeight <= 0)
                return null;

            if (packCapacityByWeight < remainingPackNb)
                remainingPackNb = (long)packCapacityByWeight;

            return new StoreExitDischargeParentDto
            {
                Id = operation.Id,
                StoreName = operation.Store?.Name,
                ContainerNo = operation.StoreReceiptContainer?.Container?.No,
                CommodityName = operation.StoreReceiptGood?.Commodity?.Name,
                Date = operation.Date,
                RemainingPackNb = remainingPackNb,
                RemainingWeight = remainingPackNb * unitWeight,
                UnitWeight = unitWeight
            };
        }

        private static decimal GetUnitWeight(TDM.Domain.Entities.StoreReceiptOperation operation)
        {
            if (operation.UnitWeight > 0)
                return operation.UnitWeight;

            return operation.PackNb > 0 ? operation.Weight / operation.PackNb : 0;
        }
    }
}
