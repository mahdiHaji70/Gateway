using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptDimensionsRevision
{
    public class RegisterStoreReceiptDimensionsRevisionCommandHandler : IRequestHandler<RegisterStoreReceiptDimensionsRevisionCommand, Guid>
    {
        private readonly IStoreReceiptHeadRepository _storeReceiptHeadRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterStoreReceiptDimensionsRevisionCommandHandler(
            IStoreReceiptHeadRepository storeReceiptHeadRepository,
            IUnitOfWork unitOfWork)
        {
            _storeReceiptHeadRepository = storeReceiptHeadRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(RegisterStoreReceiptDimensionsRevisionCommand request, CancellationToken cancellationToken)
        {
            var parent = await _storeReceiptHeadRepository.GetForRevisionAsync(request.ParentStoreReceiptId, cancellationToken)
                ?? throw new NotFoundException($"Store receipt with id '{request.ParentStoreReceiptId}'");
            if (parent.StoreReceiptStatusId != StoreReceiptStatuses.Active)
                throw new DomainValidationException("Only an active store receipt can be revised.");

            if (request.Operations == null || request.Operations.Count == 0)
                throw new DomainValidationException("At least one warehouse entry revision is required.");
            if (request.Operations.Any(x => x == null))
                throw new DomainValidationException("A warehouse entry revision cannot be null.");
            if (request.Operations.Select(x => x.StoreReceiptOperationId).Distinct().Count() != request.Operations.Count)
                throw new DomainValidationException("An entry operation cannot be revised more than once in the same request.");

            var revisions = PrepareRevisions(parent, request.Operations);
            var receipt = CopyReceiptHead(parent);
            var goodIds = CopyGoods(parent, receipt);
            var containerIds = CopyContainers(parent, receipt);
            CopyOperations(parent, receipt, revisions, goodIds, containerIds);

            receipt.SetRevisionOrigin(parent);
            await _storeReceiptHeadRepository.InsertAsync(receipt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return receipt.Id;
        }

        private static Dictionary<Guid, StoreReceiptOperationDimensionsRevision> PrepareRevisions(
            StoreReceiptHead parent, List<StoreReceiptOperationDimensionsRevision> revisions)
        {
            var changes = new Dictionary<Guid, StoreReceiptOperationDimensionsRevision>();
            foreach (var revision in revisions)
            {
                if (!revision.Width.HasValue && !revision.Height.HasValue && !revision.Length.HasValue)
                    throw new DomainValidationException("At least one dimension is required.");
                if (revision.Width < 0 || revision.Height < 0 || revision.Length < 0)
                    throw new DomainValidationException("Dimensions cannot be negative.");

                var operation = parent.StoreReceiptOperations.FirstOrDefault(x => x.Id == revision.StoreReceiptOperationId)
                    ?? throw new DomainValidationException("The operation does not belong to this store receipt.");
                if (operation.Service.Code != ServiceCode.STRG.ToString())
                    throw new DomainValidationException("Only a warehouse entry operation can be revised.");
                if (!operation.ParentId.HasValue)
                    throw new DomainValidationException("The warehouse entry must refer to a discharge operation.");
                var discharge = parent.StoreReceiptOperations.FirstOrDefault(x => x.Id == operation.ParentId.Value)
                    ?? throw new DomainValidationException("The related discharge does not belong to this store receipt.");
                if (discharge.Service.Code != ServiceCode.DIS.ToString())
                    throw new DomainValidationException("The parent operation must be a discharge.");
                if (discharge.StoreReceiptGoodId != operation.StoreReceiptGoodId
                    || discharge.StoreReceiptContainerId != operation.StoreReceiptContainerId)
                    throw new DomainValidationException("The entry and discharge must refer to the same cargo.");
                ValidateCargo(parent, operation);
                changes.Add(operation.Id, revision);

                if (!changes.TryGetValue(discharge.Id, out var dischargeRevision))
                {
                    dischargeRevision = new StoreReceiptOperationDimensionsRevision { StoreReceiptOperationId = discharge.Id };
                    changes.Add(discharge.Id, dischargeRevision);
                }
                MergeDischargeDimensions(dischargeRevision, revision);
            }
            return changes;
        }

        private static void ValidateCargo(StoreReceiptHead parent, StoreReceiptOperation operation)
        {
            if (operation.StoreReceiptGoodId.HasValue && !operation.StoreReceiptContainerId.HasValue
                && parent.StoreReceiptGoods.Any(x => x.Id == operation.StoreReceiptGoodId.Value))
                return;
            if (operation.StoreReceiptContainerId.HasValue && !operation.StoreReceiptGoodId.HasValue
                && parent.StoreReceiptContainers.Any(x => x.Id == operation.StoreReceiptContainerId.Value))
                return;
            throw new DomainValidationException("The operation cargo does not belong to this store receipt.");
        }

        private static void MergeDischargeDimensions(
            StoreReceiptOperationDimensionsRevision discharge, StoreReceiptOperationDimensionsRevision revision)
        {
            if ((discharge.Width.HasValue && revision.Width.HasValue && discharge.Width != revision.Width)
                || (discharge.Height.HasValue && revision.Height.HasValue && discharge.Height != revision.Height)
                || (discharge.Length.HasValue && revision.Length.HasValue && discharge.Length != revision.Length))
                throw new DomainValidationException("Entries linked to the same discharge cannot specify conflicting dimensions.");

            if (revision.Width.HasValue)
                discharge.Width = revision.Width;
            if (revision.Height.HasValue)
                discharge.Height = revision.Height;
            if (revision.Length.HasValue)
                discharge.Length = revision.Length;
        }

        private static StoreReceiptHead CopyReceiptHead(StoreReceiptHead parent)
        {
            var receipt = new StoreReceiptHead(
                parent.IPASStoreReceiptId, parent.TerminalCode, parent.IPASStoreReceiptNo,
                parent.IssueDate, parent.ConsigneeId, parent.ConsigneeRepId, parent.CargoTypeId,
                parent.FirstDischargeDate, parent.CreatorName, parent.TrafficId, parent.StoreReceiptStateId,
                parent.RequestId, parent.VoyageNoticeNo, parent.ArrivalTypeId,
                parent.DeclarationId, parent.ManifestItemId, parent.ThroughTransportId);

            return receipt;
        }

        private static Dictionary<Guid, Guid> CopyGoods(
            StoreReceiptHead parent, StoreReceiptHead receipt)
        {
            var goodIds = new Dictionary<Guid, Guid>();
            foreach (var good in parent.StoreReceiptGoods)
            {
                var newGood = receipt.AddGood(
                    good.CommodityId, good.PackageId, good.BrandName, good.NoBrandName,
                    good.PackNB, good.GrossWeight, good.NetWeight, good.Volume, good.Remark,
                    good.IsHeavy, good.IsNonPalletized, good.IsDamaged, good.IsVoluminous,
                    good.IsDangerous, good.DangerousNotNoticed, good.DangerousCode,
                    good.Classification, good.IgnitionTemperature, good.IgnitionTemperatureUnit);
                goodIds.Add(good.Id, newGood.Id);
            }

            return goodIds;
        }

        private static Dictionary<Guid, Guid> CopyContainers(
            StoreReceiptHead parent, StoreReceiptHead receipt)
        {
            var containerIds = new Dictionary<Guid, Guid>();
            foreach (var container in parent.StoreReceiptContainers)
            {
                var newContainer = receipt.AddContainer(
                    container.ContainerId, container.SealNumber, container.Remark,
                    container.DangerousCode, container.Classification,
                    container.IgnitionTemperature, container.IgnitionTemperatureUnit);
                containerIds.Add(container.Id, newContainer.Id);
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

            return containerIds;
        }

        private static void CopyOperations(
            StoreReceiptHead parent,
            StoreReceiptHead receipt,
            Dictionary<Guid, StoreReceiptOperationDimensionsRevision> revisions,
            Dictionary<Guid, Guid> goodIds,
            Dictionary<Guid, Guid> containerIds)
        {
            var operations = new Dictionary<Guid, StoreReceiptOperation>();
            foreach (var source in parent.StoreReceiptOperations)
            {
                var width = source.Width;
                var height = source.Height;
                var length = source.Length;
                if (revisions.TryGetValue(source.Id, out var revision))
                {
                    width = revision.Width ?? source.Width;
                    height = revision.Height ?? source.Height;
                    length = revision.Length ?? source.Length;
                }
                Guid? goodId = source.StoreReceiptGoodId.HasValue ? goodIds[source.StoreReceiptGoodId.Value] : null;
                Guid? containerId = source.StoreReceiptContainerId.HasValue ? containerIds[source.StoreReceiptContainerId.Value] : null;
                var newOperation = receipt.AddOperation(
                    null, containerId, source.OperationTypeId, source.ServiceId,
                    source.StoreId, source.Date, source.PackNb, source.Weight,
                    source.Volume, source.IsNonPalletized, source.IsDamaged, source.IsVoluminous,
                    source.IsDangerous, source.DangerousCode, source.Classification,
                    source.IgnitionTemperature, source.IgnitionTemperatureUnit, source.UnitWeight,
                    goodId, width, height, length);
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
