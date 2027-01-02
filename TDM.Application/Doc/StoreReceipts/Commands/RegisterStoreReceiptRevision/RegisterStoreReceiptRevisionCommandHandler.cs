using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptRevision
{
    public class RegisterStoreReceiptRevisionCommandHandler : IRequestHandler<RegisterStoreReceiptRevisionCommand, Guid>
    {
        private readonly IStoreReceiptHeadRepository _storeReceiptHeadRepository;
        private readonly IRepository<Package> _packageRepository;
        private readonly IRepository<Store> _storeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterStoreReceiptRevisionCommandHandler(
            IStoreReceiptHeadRepository storeReceiptHeadRepository,
            IRepository<Package> packageRepository,
            IRepository<Store> storeRepository,
            IUnitOfWork unitOfWork)
        {
            _storeReceiptHeadRepository = storeReceiptHeadRepository;
            _packageRepository = packageRepository;
            _storeRepository = storeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(RegisterStoreReceiptRevisionCommand request, CancellationToken cancellationToken)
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

            var packageIdsByGoodId = new Dictionary<Guid, Guid>();
            var dischargeRevisions = new Dictionary<Guid, DischargeRevision>();
            await PrepareRevisionsAsync(parent, request.Operations, packageIdsByGoodId, dischargeRevisions);

            var receipt = CopyReceiptHead(parent);
            var goodIds = CopyGoods(parent, receipt, packageIdsByGoodId);
            var containerIds = CopyContainers(parent, receipt, packageIdsByGoodId);
            var revisions = request.Operations.ToDictionary(x => x.StoreReceiptOperationId);
            CopyOperations(parent, receipt, revisions, dischargeRevisions, goodIds, containerIds);

            receipt.SetRevisionOrigin(parent);
            await _storeReceiptHeadRepository.InsertAsync(receipt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return receipt.Id;
        }

        private async Task PrepareRevisionsAsync(
            StoreReceiptHead parent,
            List<StoreReceiptOperationRevision> revisions,
            Dictionary<Guid, Guid> packageIdsByGoodId,
            Dictionary<Guid, DischargeRevision> dischargeRevisions)
        {
            foreach (var revision in revisions)
            {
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

                var cargoId = GetCargoId(parent, operation, revision);
                if (await _packageRepository.GetAsync(revision.PackageId) == null)
                    throw new NotFoundException($"Package with id '{revision.PackageId}'");
                if (await _storeRepository.GetAsync(revision.StoreId) == null)
                    throw new NotFoundException($"Store with id '{revision.StoreId}'");

                if (packageIdsByGoodId.TryGetValue(cargoId, out var packageId) && packageId != revision.PackageId)
                    throw new DomainValidationException("Revisions of the same good must specify the same package.");
                packageIdsByGoodId[cargoId] = revision.PackageId;

                if (!dischargeRevisions.TryGetValue(discharge.Id, out var dischargeRevision))
                    dischargeRevision = new DischargeRevision(discharge, revision.StoreId);
                if (dischargeRevision.StoreId != revision.StoreId)
                    throw new DomainValidationException("Entries linked to the same discharge must specify the same store.");
                dischargeRevision.PackNb = checked(dischargeRevision.PackNb + checked(revision.PackNb - operation.PackNb));
                dischargeRevision.Weight += revision.Weight - operation.Weight;
                dischargeRevisions[discharge.Id] = dischargeRevision;
            }
            if (dischargeRevisions.Values.Any(x => x.PackNb < 0 || x.Weight < 0))
                throw new DomainValidationException("The revisions cannot make discharge quantity or weight negative.");
        }

        private static Guid GetCargoId(
            StoreReceiptHead parent, StoreReceiptOperation operation, StoreReceiptOperationRevision revision)
        {
            if (operation.StoreReceiptGoodId.HasValue && !operation.StoreReceiptContainerId.HasValue)
            {
                if (revision.StoreReceiptContainerGoodId.HasValue)
                    throw new DomainValidationException("A container good cannot be selected for a general cargo operation.");
                if (!parent.StoreReceiptGoods.Any(x => x.Id == operation.StoreReceiptGoodId.Value))
                    throw new DomainValidationException("The operation good does not belong to this store receipt.");
                return operation.StoreReceiptGoodId.Value;
            }
            if (operation.StoreReceiptContainerId.HasValue && !operation.StoreReceiptGoodId.HasValue)
            {
                var container = parent.StoreReceiptContainers.FirstOrDefault(x => x.Id == operation.StoreReceiptContainerId.Value)
                    ?? throw new DomainValidationException("The operation container does not belong to this store receipt.");
                if (!revision.StoreReceiptContainerGoodId.HasValue
                    || !container.StoreReceiptContainerGoods.Any(x => x.Id == revision.StoreReceiptContainerGoodId.Value))
                    throw new DomainValidationException("Select a good belonging to the operation container.");
                return revision.StoreReceiptContainerGoodId.Value;
            }
            throw new DomainValidationException("The entry operation must identify a good or a container.");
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
            StoreReceiptHead parent, StoreReceiptHead receipt, Dictionary<Guid, Guid> packageIdsByGoodId)
        {
            var goodIds = new Dictionary<Guid, Guid>();
            foreach (var good in parent.StoreReceiptGoods)
            {
                var packageId = packageIdsByGoodId.TryGetValue(good.Id, out var revisedPackageId) ? revisedPackageId : good.PackageId;
                var newGood = receipt.AddGood(
                    good.CommodityId, packageId, good.BrandName, good.NoBrandName,
                    good.PackNB, good.GrossWeight, good.NetWeight, good.Volume, good.Remark,
                    good.IsHeavy, good.IsNonPalletized, good.IsDamaged, good.IsVoluminous,
                    good.IsDangerous, good.DangerousNotNoticed, good.DangerousCode,
                    good.Classification, good.IgnitionTemperature, good.IgnitionTemperatureUnit);
                goodIds.Add(good.Id, newGood.Id);
            }

            return goodIds;
        }

        private static Dictionary<Guid, Guid> CopyContainers(
            StoreReceiptHead parent, StoreReceiptHead receipt, Dictionary<Guid, Guid> packageIdsByGoodId)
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
                    var packageId = packageIdsByGoodId.TryGetValue(good.Id, out var revisedPackageId) ? revisedPackageId : good.PackageId;
                    var newGood = newContainer.AddGood(
                        good.CommodityId, packageId, good.BrandName, good.NoBrandName,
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
            Dictionary<Guid, StoreReceiptOperationRevision> revisions,
            Dictionary<Guid, DischargeRevision> dischargeRevisions,
            Dictionary<Guid, Guid> goodIds,
            Dictionary<Guid, Guid> containerIds)
        {
            var operations = new Dictionary<Guid, StoreReceiptOperation>();
            foreach (var source in parent.StoreReceiptOperations)
            {
                var storeId = source.StoreId;
                var packNb = source.PackNb;
                var weight = source.Weight;
                if (revisions.TryGetValue(source.Id, out var revision))
                {
                    storeId = revision.StoreId;
                    packNb = revision.PackNb;
                    weight = revision.Weight;
                }
                else if (dischargeRevisions.TryGetValue(source.Id, out var discharge))
                {
                    storeId = discharge.StoreId;
                    packNb = discharge.PackNb;
                    weight = discharge.Weight;
                }
                var unitWeight = source.UnitWeight;
                var isRevised = revisions.ContainsKey(source.Id) || dischargeRevisions.ContainsKey(source.Id);
                if (isRevised && parent.CargoTypeId != CargoTypes.Bulk)
                    unitWeight = CalculateUnitWeight(packNb, weight);

                Guid? goodId = source.StoreReceiptGoodId.HasValue ? goodIds[source.StoreReceiptGoodId.Value] : null;
                Guid? containerId = source.StoreReceiptContainerId.HasValue ? containerIds[source.StoreReceiptContainerId.Value] : null;
                var newOperation = receipt.AddOperation(
                    null, containerId, source.OperationTypeId, source.ServiceId,
                    storeId, source.Date, packNb, weight,
                    source.Volume, source.IsNonPalletized, source.IsDamaged, source.IsVoluminous,
                    source.IsDangerous, source.DangerousCode, source.Classification,
                    source.IgnitionTemperature, source.IgnitionTemperatureUnit, unitWeight,
                    goodId, source.Width, source.Height, source.Length);
                if (source.StoreExitDocument != null)
                    newOperation.AttachToStoreExitDocument(source.StoreExitDocument);
                newOperation.SetRevisionSource(source.Id, revision?.StoreReceiptContainerGoodId);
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

        private static decimal CalculateUnitWeight(long packNb, decimal weight)
        {
            if (packNb == 0)
            {
                if (weight != 0)
                    throw new DomainValidationException("Package quantity is required to calculate unit weight.");
                return 0;
            }
            return decimal.Round(weight / packNb, 2, MidpointRounding.AwayFromZero);
        }

        private sealed class DischargeRevision
        {
            public long PackNb { get; set; }
            public decimal Weight { get; set; }
            public Guid StoreId { get; }

            public DischargeRevision(StoreReceiptOperation discharge, Guid storeId)
            {
                PackNb = discharge.PackNb;
                Weight = discharge.Weight;
                StoreId = storeId;
            }
        }
    }
}
