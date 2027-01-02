using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportChangeOwnerStoreReceipts
{
    public class ImportChangeOwnerStoreReceiptsCommandHandler : IRequestHandler<ImportChangeOwnerStoreReceiptsCommand, List<Guid>>
    {
        private readonly IStoreReceiptExternalService _externalService;
        private readonly IStoreReceiptHeadRepository _storeReceiptRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ImportChangeOwnerStoreReceiptsCommandHandler(
            IStoreReceiptExternalService externalService,
            IStoreReceiptHeadRepository storeReceiptRepository,
            ICompanyRepository companyRepository,
            IUnitOfWork unitOfWork)
        {
            _externalService = externalService;
            _storeReceiptRepository = storeReceiptRepository;
            _companyRepository = companyRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Guid>> Handle(ImportChangeOwnerStoreReceiptsCommand request, CancellationToken cancellationToken)
        {
            // دریافت درخواست تأییدشده و صاحب کالای جدید
            var approvedRequests = await _externalService.GetChangeOwnerRequests(request.TerminalCode, true, cancellationToken);
            var changeOwnerRequest = approvedRequests.SingleOrDefault(x => x.RequestId == request.RequestId)
                ?? throw new DomainValidationException("The change-owner request has not been approved for this terminal.");

            if (await _storeReceiptRepository.ExistsByRequestIdAsync(request.RequestId, request.TerminalCode, cancellationToken))
                throw new DomainValidationException("This change-owner request has already been imported.");

            if (changeOwnerRequest.NewOwner.Count != 1 || string.IsNullOrWhiteSpace(changeOwnerRequest.NewOwner[0].NationalID))
                throw new DomainValidationException("The request must identify one new cargo owner.");

            var nationalId = changeOwnerRequest.NewOwner[0].NationalID;
            var companies = await _companyRepository.GetByNationalIdsAsync([nationalId], cancellationToken);
            var owner = companies.SingleOrDefault(x => x.NationalId == nationalId)
                ?? throw new DomainValidationException("The new cargo owner was not found in TDM.");

            var parentNumbers = changeOwnerRequest.WarehouseReceipts.Select(x => x.No!).ToList();
            if (parentNumbers.Count == 0 || parentNumbers.Any(string.IsNullOrWhiteSpace)
                || parentNumbers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != parentNumbers.Count)
                throw new DomainValidationException("The request must identify the parent receipts.");

            var parents = await _storeReceiptRepository.GetForChangeOwnerAsync(request.TerminalCode, parentNumbers, cancellationToken);
            if (parents.Count != parentNumbers.Count)
                throw new DomainValidationException("All active parent receipts must be available in TDM.");

            var receivedReceipts = await _externalService.GetStoreReceiptsByRequestId(request.RequestId, request.TerminalCode, cancellationToken);
            if (receivedReceipts.Count != parents.Count)
                throw new DomainValidationException("All renamed receipts must be available before import.");

            var receipts = new List<StoreReceiptHead>();
            var usedParentIds = new HashSet<Guid>();
            foreach (var source in receivedReceipts)
            {
                if (source.RequestId != request.RequestId || source.TerminalCode != request.TerminalCode
                    || source.StoreReceiptStatusId != StoreReceiptStatuses.Renamed)
                    throw new DomainValidationException("The received receipt does not belong to this change-owner request.");

                var alreadyImported = await _storeReceiptRepository.ExistsByIpasStoreReceiptNoAsync(
                    source.IPASStoreReceiptNo, cancellationToken);
                var repeatedInResponse = receipts.Any(x => x.IPASStoreReceiptNo == source.IPASStoreReceiptNo
                    || x.IPASStoreReceiptId == source.IPASStoreReceiptId);
                if (alreadyImported || repeatedInResponse)
                    throw new DomainValidationException("The renamed receipt has already been imported or was received more than once.");

                var parentNo = source.SourceWarehouseReceiptNos?.Trim();
                if (string.IsNullOrWhiteSpace(parentNo) && parents.Count == 1)
                    parentNo = parents[0].IPASStoreReceiptNo;

                var parent = parents.SingleOrDefault(x => x.IPASStoreReceiptNo == parentNo)
                    ?? throw new DomainValidationException("The renamed receipt does not identify a parent in this request.");
                if (!usedParentIds.Add(parent.Id))
                    throw new DomainValidationException("More than one renamed receipt was received for the same parent.");

                // فقط صاحب کالا تغییر می‌کند؛ سایر مشخصات و عملیات از والد کپی می‌شوند.
                var receipt = new StoreReceiptHead(
                    source.IPASStoreReceiptId, parent.TerminalCode, source.IPASStoreReceiptNo, source.IssueDate,
                    owner.Id, parent.ConsigneeRepId, parent.CargoTypeId, parent.FirstDischargeDate,
                    parent.CreatorName, parent.TrafficId, parent.StoreReceiptStateId, request.RequestId,
                    parent.VoyageNoticeNo, parent.ArrivalTypeId, parent.DeclarationId, parent.ManifestItemId, parent.ThroughTransportId);

                var goodIdMap = CopyGoods(parent, receipt);
                var containerIdMap = CopyContainers(parent, receipt);
                CopyOperations(parent, receipt, goodIdMap, containerIdMap);
                receipt.SetOrigin(StoreReceiptStatuses.Renamed, parent.IPASStoreReceiptNo, [parent]);
                receipts.Add(receipt);
            }

            foreach (var parent in parents)
                parent.MarkAsParent(StoreReceiptStatuses.Renamed);

            await _storeReceiptRepository.InsertRangeAsync(receipts);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return receipts.Select(x => x.Id).ToList();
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
