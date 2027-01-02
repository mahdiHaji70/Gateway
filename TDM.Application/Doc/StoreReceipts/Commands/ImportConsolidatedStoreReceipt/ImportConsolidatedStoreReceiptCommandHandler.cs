using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportConsolidatedStoreReceipt
{
    public class ImportConsolidatedStoreReceiptCommandHandler : IRequestHandler<ImportConsolidatedStoreReceiptCommand, Guid>
    {
        private readonly IStoreReceiptExternalService _externalService;
        private readonly IStoreReceiptHeadRepository _storeReceiptRepository;
        private readonly IRepository<StoreReceiptState> _storeReceiptStateRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ImportConsolidatedStoreReceiptCommandHandler(
            IStoreReceiptExternalService externalService,
            IStoreReceiptHeadRepository storeReceiptRepository,
            IRepository<StoreReceiptState> storeReceiptStateRepository,
            IUnitOfWork unitOfWork)
        {
            _externalService = externalService;
            _storeReceiptRepository = storeReceiptRepository;
            _storeReceiptStateRepository = storeReceiptStateRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(ImportConsolidatedStoreReceiptCommand request, CancellationToken cancellationToken)
        {
            // دریافت درخواست تجمیع تأییدشده و قبض حاصل از آن
            var approvedRequests = await _externalService.GetConsolidateRequests(request.TerminalCode, true, cancellationToken);
            var consolidateRequest = approvedRequests.SingleOrDefault(x => x.RequestId == request.RequestId)
                ?? throw new DomainValidationException("The consolidation request has not been approved for this terminal.");

            if (await _storeReceiptRepository.ExistsByRequestIdAsync(request.RequestId, request.TerminalCode, cancellationToken))
                throw new DomainValidationException("This consolidation request has already been imported.");

            var parentNumbers = consolidateRequest.SourceWarehouseReceipts.Select(x => x.No!).ToList();
            if (parentNumbers.Count < 2 || parentNumbers.Any(string.IsNullOrWhiteSpace)
                || parentNumbers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != parentNumbers.Count)
                throw new DomainValidationException("The consolidation request must identify at least two different parent receipts.");

            var receivedReceipts = await _externalService.GetStoreReceiptsByRequestId(request.RequestId, request.TerminalCode, cancellationToken);
            if (receivedReceipts.Count != 1)
                throw new DomainValidationException("Exactly one consolidated receipt must be available before import.");

            var source = receivedReceipts[0];
            if (source.RequestId != request.RequestId || source.TerminalCode != request.TerminalCode
                || source.StoreReceiptStatusId != StoreReceiptStatuses.Consolidated)
                throw new DomainValidationException("The received receipt does not belong to this consolidation request.");

            if (await _storeReceiptRepository.ExistsByIpasStoreReceiptNoAsync(source.IPASStoreReceiptNo, cancellationToken))
                throw new DomainValidationException("The consolidated receipt has already been imported.");

            // دریافت همه والدها همراه کالا، کانتینر و عملیات
            var parents = await _storeReceiptRepository.GetForConsolidationAsync(request.TerminalCode, parentNumbers, cancellationToken);
            if (parents.Count != parentNumbers.Count)
                throw new DomainValidationException("All active parent receipts must be available in TDM before consolidation.");

            var firstParent = parents[0];
            foreach (var parent in parents)
            {
                if (parent.CargoTypeId != source.CargoTypeId)
                    throw new DomainValidationException("Parent receipts must have the same cargo type as the consolidated receipt.");

                var sameOwner = parent.ConsigneeId == firstParent.ConsigneeId
                    && parent.ConsigneeRepId == firstParent.ConsigneeRepId;
                var sameSource = parent.DeclarationId == firstParent.DeclarationId
                    && parent.ManifestItemId == firstParent.ManifestItemId
                    && parent.ThroughTransportId == firstParent.ThroughTransportId;
                var sameTraffic = parent.TrafficId == firstParent.TrafficId
                    && parent.ArrivalTypeId == firstParent.ArrivalTypeId;

                if (!sameOwner || !sameSource || !sameTraffic)
                    throw new DomainValidationException("Parent receipts must have compatible ownership, source documents and traffic.");
            }

            var stateId = source.StoreReceiptStateId;
            if (stateId == Guid.Empty)
            {
                var states = await _storeReceiptStateRepository.GetAllAsync();
                var state = states.FirstOrDefault(x => x.Code == source.StoreReceiptStateCode)
                    ?? states.FirstOrDefault(x => x.Name == source.StoreReceiptStateName);
                stateId = state?.Id ?? throw new DomainValidationException("The received store receipt state was not found in TDM.");
            }

            var receipt = new StoreReceiptHead(
                source.IPASStoreReceiptId, source.TerminalCode, source.IPASStoreReceiptNo, source.IssueDate,
                firstParent.ConsigneeId, firstParent.ConsigneeRepId, firstParent.CargoTypeId,
                parents.Min(x => x.FirstDischargeDate),
                string.IsNullOrWhiteSpace(source.CreatorName) ? firstParent.CreatorName : source.CreatorName,
                firstParent.TrafficId, stateId, request.RequestId, source.VoyageNoticeNo ?? firstParent.VoyageNoticeNo,
                firstParent.ArrivalTypeId, firstParent.DeclarationId, firstParent.ManifestItemId, firstParent.ThroughTransportId);

            // تمام عملیات زیر یک قبض قرار می‌گیرند؛ مقدار و وزن واحد ردیف‌ها تغییر نمی‌کند.
            foreach (var parent in parents)
            {
                var goodIdMap = CopyGoods(parent, receipt);
                var containerIdMap = CopyContainers(parent, receipt);
                CopyOperations(parent, receipt, goodIdMap, containerIdMap);
            }

            receipt.SetOrigin(StoreReceiptStatuses.Consolidated, string.Join(",", parentNumbers), parents);
            foreach (var parent in parents)
                parent.MarkAsParent(StoreReceiptStatuses.Consolidated);

            await _storeReceiptRepository.InsertAsync(receipt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return receipt.Id;
        }

        private static Dictionary<Guid, Guid> CopyGoods(
            StoreReceiptHead parent, StoreReceiptHead receipt)
        {
            var goodIdMap = new Dictionary<Guid, Guid>();
            foreach (var good in parent.StoreReceiptGoods)
            {
                var newGood = receipt.AddGood(
                    good.CommodityId, good.PackageId, good.BrandName, good.NoBrandName,
                    good.PackNB, good.GrossWeight, good.NetWeight, good.Volume, good.Remark,
                    good.IsHeavy, good.IsNonPalletized, good.IsDamaged, good.IsVoluminous,
                    good.IsDangerous, good.DangerousNotNoticed, good.DangerousCode,
                    good.Classification, good.IgnitionTemperature, good.IgnitionTemperatureUnit);
                goodIdMap.Add(good.Id, newGood.Id);
            }

            return goodIdMap;
        }

        private static Dictionary<Guid, Guid> CopyContainers(
            StoreReceiptHead parent, StoreReceiptHead receipt)
        {
            var containerIdMap = new Dictionary<Guid, Guid>();
            foreach (var container in parent.StoreReceiptContainers)
            {
                var newContainer = receipt.AddContainer(
                    container.ContainerId, container.SealNumber, container.Remark,
                    container.DangerousCode, container.Classification,
                    container.IgnitionTemperature, container.IgnitionTemperatureUnit);
                containerIdMap.Add(container.Id, newContainer.Id);
                foreach (var good in container.StoreReceiptContainerGoods)
                {
                    var newGood = newContainer.AddGood(
                        good.CommodityId, good.PackageId, good.BrandName, good.NoBrandName,
                        good.PackNB, good.GrossWeight, good.NetWeight, good.Volume,
                        good.IsHeavy, good.IsNonPalletized, good.IsDamaged, good.IsVoluminous,
                        good.IsDangerous, good.DangerousNotNoticed);
                    newGood.SetRevisionSource(good.Id);
                }
            }

            return containerIdMap;
        }

        private static void CopyOperations(
            StoreReceiptHead parent,
            StoreReceiptHead receipt,
            Dictionary<Guid, Guid> goodIdMap,
            Dictionary<Guid, Guid> containerIdMap)
        {
            var operations = new Dictionary<Guid, StoreReceiptOperation>();
            foreach (var source in parent.StoreReceiptOperations)
            {
                Guid? goodId = source.StoreReceiptGoodId.HasValue ? goodIdMap[source.StoreReceiptGoodId.Value] : null;
                Guid? containerId = source.StoreReceiptContainerId.HasValue ? containerIdMap[source.StoreReceiptContainerId.Value] : null;
                var newOperation = receipt.AddOperation(
                    null, containerId, source.OperationTypeId, source.ServiceId,
                    source.StoreId, source.Date, source.PackNb, source.Weight,
                    source.Volume, source.IsNonPalletized, source.IsDamaged, source.IsVoluminous,
                    source.IsDangerous, source.DangerousCode, source.Classification,
                    source.IgnitionTemperature, source.IgnitionTemperatureUnit, source.UnitWeight,
                    goodId, source.Width, source.Height, source.Length);
                if (source.StoreExitDocument != null)
                    newOperation.AttachToStoreExitDocument(source.StoreExitDocument);
                newOperation.SetRevisionSource(source.Id);
                operations.Add(source.Id, newOperation);
            }

            foreach (var source in parent.StoreReceiptOperations)
            {
                if (!source.ParentId.HasValue)
                    continue;
                if (!operations.TryGetValue(source.ParentId.Value, out var newParent))
                    throw new DomainValidationException("The parent operation does not belong to this store receipt.");
                operations[source.Id].SetParent(newParent.Id);
            }
        }
    }
}
