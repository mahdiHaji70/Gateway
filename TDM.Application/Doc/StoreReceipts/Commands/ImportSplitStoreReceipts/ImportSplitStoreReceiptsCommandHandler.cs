using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportSplitStoreReceipts
{
    public class ImportSplitStoreReceiptsCommandHandler : IRequestHandler<ImportSplitStoreReceiptsCommand, List<Guid>>
    {
        private readonly IStoreReceiptExternalService _externalService;
        private readonly IStoreReceiptHeadRepository _storeReceiptRepository;
        private readonly IRepository<StoreReceiptState> _storeReceiptStateRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ImportSplitStoreReceiptsCommandHandler(
            IStoreReceiptExternalService externalService,
            IStoreReceiptHeadRepository repository,
            IRepository<StoreReceiptState> stateRepository,
            IUnitOfWork unitOfWork)
        {
            _externalService = externalService;
            _storeReceiptRepository = repository;
            _storeReceiptStateRepository = stateRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Guid>> Handle(ImportSplitStoreReceiptsCommand request, CancellationToken cancellationToken)
        {
            // دریافت درخواست تأییدشده و قبض والد
            var approvedRequests = await _externalService.GetSplitRequests(request.TerminalCode, true, cancellationToken);
            var splitRequest = approvedRequests.SingleOrDefault(x => x.RequestId == request.RequestId)
                ?? throw new DomainValidationException("The split request has not been approved for this terminal.");

            if (string.IsNullOrWhiteSpace(splitRequest.WarehouseReceiptNo))
                throw new DomainValidationException("The split request does not identify the parent receipt.");

            if (await _storeReceiptRepository.ExistsByRequestIdAsync(request.RequestId, request.TerminalCode, cancellationToken))
                throw new DomainValidationException("This split request has already been imported.");

            var parent = await _storeReceiptRepository.GetForSplitAsync(request.TerminalCode, splitRequest.WarehouseReceiptNo, cancellationToken)
                ?? throw new DomainValidationException("The active parent receipt was not found in TDM.");

            // دریافت و بررسی قبض‌های حاصل از تفکیک
            var receivedReceipts = await _externalService.GetStoreReceiptsByRequestId(request.RequestId, request.TerminalCode, cancellationToken);
            if (splitRequest.Items.Count < 2 || receivedReceipts.Count != splitRequest.Items.Count)
                throw new DomainValidationException("All child receipts of the approved split request must be available before import.");

            var receiptIds = receivedReceipts.Select(x => x.IPASStoreReceiptId).Distinct().ToList();
            var receiptNumbers = receivedReceipts.Select(x => x.IPASStoreReceiptNo)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            if (receiptIds.Count != receivedReceipts.Count || receiptNumbers.Count != receivedReceipts.Count)
                throw new DomainValidationException("Duplicate child receipts were received.");

            foreach (var receipt in receivedReceipts)
            {
                if (receipt.RequestId != request.RequestId || receipt.TerminalCode != request.TerminalCode)
                    throw new DomainValidationException("A child receipt belongs to another request or terminal.");
                if (receipt.StoreReceiptStatusId != StoreReceiptStatuses.Split)
                    throw new DomainValidationException("A received receipt is not a split receipt.");
                if (receipt.IPASStoreReceiptId == Guid.Empty || string.IsNullOrWhiteSpace(receipt.IPASStoreReceiptNo))
                    throw new DomainValidationException("The child receipt identity is invalid.");

                if (receipt.IPASStoreReceiptId == parent.IPASStoreReceiptId || receipt.IPASStoreReceiptNo == parent.IPASStoreReceiptNo)
                    throw new DomainValidationException("The child receipt must be different from the parent receipt.");
                if (receipt.CargoTypeId != parent.CargoTypeId)
                    throw new DomainValidationException("The child receipt must have the same cargo type as its parent.");
                var hasGoods = receipt.StoreReceiptGoods != null && receipt.StoreReceiptGoods.Count > 0;
                var hasContainers = receipt.StoreReceiptContainers != null && receipt.StoreReceiptContainers.Count > 0;
                if (!hasGoods && !hasContainers)
                    throw new DomainValidationException("A split receipt must contain cargo.");
                if (!string.IsNullOrWhiteSpace(receipt.SourceWarehouseReceiptNos))
                {
                    var parentNos = receipt.SourceWarehouseReceiptNos.Split([',', '،', ';', '؛', '\r', '\n'],
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if (parentNos.Length != 1 || parentNos[0] != parent.IPASStoreReceiptNo)
                        throw new DomainValidationException("The child receipt identifies a different parent.");
                }

                if (await _storeReceiptRepository.ExistsByIpasStoreReceiptNoAsync(receipt.IPASStoreReceiptNo, cancellationToken))
                    throw new DomainValidationException($"Receipt '{receipt.IPASStoreReceiptNo}' has already been imported.");
            }

            // ساخت قبض‌های فرزند و تخصیص عملیات آن‌ها
            var states = (await _storeReceiptStateRepository.GetAllAsync())?.ToList() ?? [];
            var operations = GetOperationBalances(parent);
            var children = new List<StoreReceiptHead>();
            foreach (var source in receivedReceipts.OrderBy(x => x.IssueDate).ThenBy(x => x.IPASStoreReceiptNo, StringComparer.Ordinal))
            {
                var stateId = ResolveStateId(source, states);
                var child = CreateReceipt(parent, source, stateId);
                CopyGoods(parent, child, source, operations);
                CopyContainers(parent, child, source, operations);
                child.SetOrigin(StoreReceiptStatuses.Split, parent.IPASStoreReceiptNo, [parent]);
                children.Add(child);
            }

            // ثبت همه قبض‌ها و تغییر وضعیت والد با یک ذخیره
            if (operations.Any(x => x.RemainingQuantity != 0 || x.RemainingWeight != 0 || x.RemainingVolume != 0))
                throw new DomainValidationException("The split receipts do not cover all quantities, weights and volumes of the parent operations.");
            parent.MarkAsParent(StoreReceiptStatuses.Split);
            await _storeReceiptRepository.InsertRangeAsync(children);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return children.Select(x => x.Id).ToList();
        }

        private static Guid ResolveStateId(StoreReceiptHeadDto receipt, List<StoreReceiptState> states)
        {
            if (receipt.StoreReceiptStateId != Guid.Empty)
                return receipt.StoreReceiptStateId;
            var state = states.FirstOrDefault(x => x.Code == receipt.StoreReceiptStateCode)
                ?? states.FirstOrDefault(x => x.Name == receipt.StoreReceiptStateName);
            return state?.Id ?? throw new DomainValidationException("The received store receipt state was not found in TDM.");
        }

        private static StoreReceiptHead CreateReceipt(StoreReceiptHead parent, StoreReceiptHeadDto source, Guid stateId)
        {
            return new StoreReceiptHead(
                source.IPASStoreReceiptId, source.TerminalCode, source.IPASStoreReceiptNo, source.IssueDate,
                parent.ConsigneeId, parent.ConsigneeRepId, parent.CargoTypeId,
                source.FirstDischargeDate == default ? parent.FirstDischargeDate : source.FirstDischargeDate,
                string.IsNullOrWhiteSpace(source.CreatorName) ? parent.CreatorName : source.CreatorName,
                parent.TrafficId, stateId, source.RequestId, source.VoyageNoticeNo ?? parent.VoyageNoticeNo,
                parent.ArrivalTypeId, parent.DeclarationId, parent.ManifestItemId, parent.ThroughTransportId);
        }

        private static void CopyGoods(StoreReceiptHead parent, StoreReceiptHead child, StoreReceiptHeadDto received,
            List<OperationBalance> operations)
        {
            foreach (var source in received.StoreReceiptGoods ?? [])
            {
                var original = FindParentGood(parent, source);
                var good = child.AddGood(
                    original.CommodityId, original.PackageId, original.BrandName, original.NoBrandName,
                    source.PackNB, source.GrossWeight, source.NetWeight, source.Volume, source.Remark ?? original.Remark,
                    original.IsHeavy, original.IsNonPalletized, original.IsDamaged, original.IsVoluminous,
                    original.IsDangerous, original.DangerousNotNoticed, original.DangerousCode, original.Classification,
                    original.IgnitionTemperature, original.IgnitionTemperatureUnit);
                var isBulk = parent.CargoTypeId == CargoTypes.Bulk;
                var cargo = new SplitCargo
                {
                    Receipt = child,
                    ParentGoodId = original.Id,
                    GoodId = good.Id,
                    Quantity = GetQuantity(good.PackNB, isBulk),
                    Weight = isBulk ? good.GrossWeight : 0,
                    UnitWeight = isBulk ? 0 : good.GrossWeight
                };
                AllocateOperations(cargo, operations);
            }
        }

        private static StoreReceiptGood FindParentGood(StoreReceiptHead parent, StoreReceiptGoodDto source)
        {
            var goods = parent.StoreReceiptGoods.AsEnumerable();
            if (source.CommodityId != Guid.Empty)
                goods = goods.Where(x => x.CommodityId == source.CommodityId);
            else
                goods = goods.Where(x => x.Commodity.HsCode == source.HsCode);

            if (source.PackageId != Guid.Empty)
                goods = goods.Where(x => x.PackageId == source.PackageId);
            else
                goods = goods.Where(x => x.Package.Code == source.PackageTypeCode);

            goods = goods.Where(x => x.NoBrandName == source.NoBrandName);
            if (!source.NoBrandName)
                goods = goods.Where(x => x.BrandName == (source.BrandName ?? string.Empty));

            if (parent.CargoTypeId != CargoTypes.Bulk)
            {
                goods = goods.Where(good => parent.StoreReceiptOperations.Any(operation =>
                    operation.StoreReceiptGoodId == good.Id && operation.UnitWeight == source.GrossWeight));
            }

            var matches = goods.ToList();
            if (matches.Count != 1)
                throw new DomainValidationException("The received cargo and unit weight do not uniquely identify parent cargo.");

            return matches[0];
        }

        private static void CopyContainers(StoreReceiptHead parent, StoreReceiptHead child, StoreReceiptHeadDto received,
            List<OperationBalance> operations)
        {
            foreach (var source in received.StoreReceiptContainers ?? [])
            {
                var matches = parent.StoreReceiptContainers.Where(x => x.Container.No == source.ContainerNo).ToList();
                if (matches.Count != 1)
                    throw new DomainValidationException("The received container does not uniquely identify a parent container.");
                var original = matches[0];
                if (source.StoreReceiptContainerGoods == null || source.StoreReceiptContainerGoods.Count == 0)
                    throw new DomainValidationException("A split container must contain cargo.");
                var container = child.AddContainer(original.ContainerId,
                    string.IsNullOrWhiteSpace(source.SealNumber) ? original.SealNumber : source.SealNumber,
                    source.Remark ?? original.Remark, original.DangerousCode, original.Classification,
                    original.IgnitionTemperature, original.IgnitionTemperatureUnit);
                foreach (var item in source.StoreReceiptContainerGoods)
                {
                    var goods = original.StoreReceiptContainerGoods.Where(x =>
                        (item.CommodityId != Guid.Empty ? x.CommodityId == item.CommodityId : x.Commodity.HsCode == item.HsCode)
                        && (item.PackageId != Guid.Empty ? x.PackageId == item.PackageId : x.Package.Code == item.PackageTypeCode)
                        && x.GrossWeight == item.GrossWeight).ToList();
                    if (goods.Count != 1)
                        throw new DomainValidationException("The received container cargo does not uniquely identify a parent good and unit weight.");
                    var previous = goods[0];
                    var good = container.AddGood(previous.CommodityId, previous.PackageId, previous.BrandName, previous.NoBrandName,
                        item.PackNB, item.GrossWeight, item.NetWeight, item.Volume,
                        previous.IsHeavy, previous.IsNonPalletized, previous.IsDamaged, previous.IsVoluminous,
                        previous.IsDangerous, previous.DangerousNotNoticed);
                    good.SetRevisionSource(previous.Id);
                    if (original.StoreReceiptContainerGoods.Count(x => x.GrossWeight == good.GrossWeight) != 1)
                        throw new DomainValidationException("The parent container does not uniquely identify the cargo with this unit weight.");

                    var cargo = new SplitCargo
                    {
                        Receipt = child,
                        ParentContainerId = original.Id,
                        ContainerId = container.Id,
                        Quantity = GetQuantity(good.PackNB, false),
                        UnitWeight = good.GrossWeight
                    };
                    AllocateOperations(cargo, operations);
                }
            }
        }
        private static List<OperationBalance> GetOperationBalances(StoreReceiptHead parent)
        {
            var isBulk = parent.CargoTypeId == CargoTypes.Bulk;
            var operations = parent.StoreReceiptOperations.OrderBy(x => x.Date).ThenBy(x => x.Id).ToList();
            if (operations.Count == 0)
                throw new DomainValidationException("The parent receipt has no operations to split.");
            if (operations.Any(x => x.Service.Code != ServiceCode.DIS.ToString() && x.Service.Code != ServiceCode.STRG.ToString()))
                throw new DomainValidationException("The receipt contains an unsupported operation type.");

            var balances = operations.Select(x => new OperationBalance(x)).ToList();
            var discharges = balances.Where(x => x.Source.Service.Code == ServiceCode.DIS.ToString()).ToList();
            var warehouseEntries = balances.Where(x => x.Source.Service.Code == ServiceCode.STRG.ToString()).ToList();
            foreach (var balance in balances)
            {
                var source = balance.Source;
                if (source.PackNb < 0 || source.Weight < 0 || source.Volume < 0 || source.UnitWeight < 0)
                    throw new DomainValidationException("Parent operation quantities cannot be negative.");
                if (isBulk && source.PackNb != 0)
                    throw new DomainValidationException("Bulk operations cannot have package quantities.");
                if (!isBulk && source.PackNb == 0 && source.Weight != 0)
                    throw new DomainValidationException("A counted operation with weight must have a package quantity.");
                if (!isBulk && source.PackNb > 0
                    && decimal.Round(source.Weight / source.PackNb, 2, MidpointRounding.AwayFromZero) != source.UnitWeight)
                    throw new DomainValidationException("The parent operation unit weight does not match its quantity and weight.");
            }
            foreach (var entry in warehouseEntries)
            {
                var discharge = discharges.FirstOrDefault(x => x.Source.Id == entry.Source.ParentId)
                    ?? throw new DomainValidationException("A warehouse entry does not identify a discharge in the parent receipt.");
                if (entry.Source.StoreReceiptGoodId != discharge.Source.StoreReceiptGoodId
                    || entry.Source.StoreReceiptContainerId != discharge.Source.StoreReceiptContainerId)
                    throw new DomainValidationException("The warehouse entry and its discharge identify different cargo.");
                entry.Discharge = discharge;
            }
            foreach (var discharge in discharges)
            {
                var entries = warehouseEntries.Where(x => x.Discharge == discharge).ToList();
                if (entries.Sum(x => x.RemainingQuantity) > discharge.RemainingQuantity || entries.Sum(x => x.RemainingWeight) > discharge.RemainingWeight)
                    throw new DomainValidationException("Warehouse entries exceed the quantity or weight of their discharge.");
            }
            return balances;
        }

        private static long GetQuantity(decimal quantity, bool isBulk)
        {
            if (isBulk)
            {
                if (quantity != 0)
                    throw new DomainValidationException("Bulk cargo cannot have a package quantity.");
                return 0;
            }
            if (quantity <= 0 || decimal.Truncate(quantity) != quantity || quantity > long.MaxValue)
                throw new DomainValidationException("Counted cargo requires a positive whole package quantity.");
            return (long)quantity;
        }

        private static void AllocateOperations(SplitCargo cargo, List<OperationBalance> operations)
        {
            var isBulk = cargo.Receipt.CargoTypeId == CargoTypes.Bulk;
            if ((isBulk && cargo.Weight <= 0) || cargo.UnitWeight < 0)
                throw new DomainValidationException("The split cargo quantity or weight is invalid.");

            // Entries are already ordered by date; only matching unit weights are allocated.
            AllocateWarehouseEntries(cargo, operations);
            // Reserve the remaining warehouse entries before allocating discharge-only cargo.
            AllocateRemainingDischarges(cargo, operations);

            if (!IsComplete(cargo))
                throw new DomainValidationException($"There are insufficient parent operations for unit weight '{cargo.UnitWeight}'.");
        }

        private static void AllocateWarehouseEntries(SplitCargo cargo, List<OperationBalance> operations)
        {
            var isBulk = cargo.Receipt.CargoTypeId == CargoTypes.Bulk;
            var entries = operations.Where(x => x.Source.Service.Code == ServiceCode.STRG.ToString()
                && MatchesCargoAndUnitWeight(x.Source, cargo));
            foreach (var entry in entries)
            {
                if (IsComplete(cargo))
                    break;
                var quantity = isBulk ? 0 : Math.Min(cargo.Quantity, entry.RemainingQuantity);
                var weight = isBulk ? Math.Min(cargo.Weight, entry.RemainingWeight) : entry.GetWeight(quantity);
                if ((isBulk && weight == 0) || (!isBulk && quantity == 0))
                    continue;
                var discharge = entry.Discharge!;
                if (quantity > discharge.RemainingQuantity || weight > discharge.RemainingWeight)
                    throw new DomainValidationException("The warehouse entry exceeds the remaining discharge balance.");

                var dischargeVolume = discharge.Take(quantity, weight);
                var newDischarge = AddDischarge(discharge.Source, cargo, quantity, weight, dischargeVolume);

                var entryVolume = entry.Take(quantity, weight);
                CopyOperation(entry.Source, cargo, newDischarge.Id, quantity, weight, entryVolume);
                ReduceRemainingCargo(cargo, quantity, weight);
            }

        }

        private static void AllocateRemainingDischarges(SplitCargo cargo, List<OperationBalance> operations)
        {
            var isBulk = cargo.Receipt.CargoTypeId == CargoTypes.Bulk;
            var discharges = operations.Where(x => x.Source.Service.Code == ServiceCode.DIS.ToString()
                && MatchesCargoAndUnitWeight(x.Source, cargo));
            foreach (var discharge in discharges)
            {
                if (IsComplete(cargo))
                    break;
                var reserved = operations.Where(x => x.Discharge == discharge).ToList();
                var quantityAvailable = discharge.RemainingQuantity - reserved.Sum(x => x.RemainingQuantity);
                var weightAvailable = discharge.RemainingWeight - reserved.Sum(x => x.RemainingWeight);
                if (!isBulk && quantityAvailable > 0
                    && decimal.Round(weightAvailable / quantityAvailable, 2, MidpointRounding.AwayFromZero) != cargo.UnitWeight)
                    continue;
                var quantity = isBulk ? 0 : Math.Min(cargo.Quantity, quantityAvailable);
                decimal weight;
                if (isBulk)
                    weight = Math.Min(cargo.Weight, weightAvailable);
                else
                    weight = CalculateWeight(quantity, quantityAvailable, weightAvailable);
                if ((isBulk && weight == 0) || (!isBulk && quantity == 0))
                    continue;
                var volume = discharge.Take(quantity, weight);
                AddDischarge(discharge.Source, cargo, quantity, weight, volume);
                ReduceRemainingCargo(cargo, quantity, weight);
            }
        }

        private static void ReduceRemainingCargo(SplitCargo cargo, long quantity, decimal weight)
        {
            var isBulk = cargo.Receipt.CargoTypeId == CargoTypes.Bulk;
            if (isBulk)
                cargo.Weight -= weight;
            else
                cargo.Quantity -= quantity;
        }

        private static bool MatchesCargoAndUnitWeight(StoreReceiptOperation source, SplitCargo cargo)
        {
            var isBulk = cargo.Receipt.CargoTypeId == CargoTypes.Bulk;
            if (!isBulk && source.UnitWeight != cargo.UnitWeight)
                return false;

            return source.StoreReceiptGoodId == cargo.ParentGoodId
                && source.StoreReceiptContainerId == cargo.ParentContainerId;
        }

        private static decimal CalculateWeight(long quantity, long availableQuantity, decimal availableWeight)
        {
            if (quantity == 0)
                return 0;
            if (quantity == availableQuantity)
                return availableWeight;

            return decimal.Round(availableWeight * quantity / availableQuantity, 2, MidpointRounding.AwayFromZero);
        }

        private static bool IsComplete(SplitCargo cargo)
        {
            if (cargo.Receipt.CargoTypeId == CargoTypes.Bulk)
                return cargo.Weight == 0;

            return cargo.Quantity == 0;
        }

        private static StoreReceiptOperation AddDischarge(StoreReceiptOperation source, SplitCargo cargo,
            long quantity, decimal weight, decimal volume)
        {
            var unitWeight = cargo.Receipt.CargoTypeId == CargoTypes.Bulk ? source.UnitWeight : cargo.UnitWeight;
            var discharge = cargo.Receipt.StoreReceiptOperations.FirstOrDefault(x =>
                x.SourceOperationId == source.Id
                && x.StoreReceiptGoodId == cargo.GoodId
                && x.StoreReceiptContainerId == cargo.ContainerId
                && x.UnitWeight == unitWeight);

            if (discharge == null)
                return CopyOperation(source, cargo, null, quantity, weight, volume);

            // Several warehouse entries can share one discharge in the child receipt.
            discharge.Update(
                null, cargo.Receipt.Id, cargo.ContainerId, source.OperationTypeId, source.ServiceId, source.StoreId,
                source.Date, discharge.PackNb + quantity, discharge.Weight + weight, discharge.Volume + volume,
                source.IsNonPalletized, source.IsDamaged, source.IsVoluminous, source.IsDangerous,
                source.DangerousCode, source.Classification, source.IgnitionTemperature, source.IgnitionTemperatureUnit,
                discharge.UnitWeight, cargo.GoodId, source.Width, source.Height, source.Length);
            return discharge;
        }

        private static StoreReceiptOperation CopyOperation(StoreReceiptOperation source, SplitCargo cargo,
            Guid? parentId, long quantity, decimal weight, decimal volume)
        {
            var operation = cargo.Receipt.AddOperation(
                parentId, cargo.ContainerId, source.OperationTypeId, source.ServiceId, source.StoreId,
                source.Date, quantity, weight, volume, source.IsNonPalletized, source.IsDamaged,
                source.IsVoluminous, source.IsDangerous, source.DangerousCode, source.Classification,
                source.IgnitionTemperature, source.IgnitionTemperatureUnit,
                cargo.Receipt.CargoTypeId == CargoTypes.Bulk ? source.UnitWeight : cargo.UnitWeight,
                cargo.GoodId, source.Width, source.Height, source.Length);
            operation.SetRevisionSource(source.Id);
            if (source.StoreExitDocument != null)
                operation.AttachToStoreExitDocument(source.StoreExitDocument);
            return operation;
        }

        private sealed class SplitCargo
        {
            public StoreReceiptHead Receipt { get; set; } = null!;
            public Guid? ParentGoodId { get; set; }
            public Guid? ParentContainerId { get; set; }
            public Guid? GoodId { get; set; }
            public Guid? ContainerId { get; set; }
            public long Quantity { get; set; }
            public decimal Weight { get; set; }
            public decimal UnitWeight { get; set; }
        }

        private sealed class OperationBalance
        {
            public StoreReceiptOperation Source { get; }
            public OperationBalance? Discharge { get; set; }
            public long RemainingQuantity { get; private set; }
            public decimal RemainingWeight { get; private set; }
            public decimal RemainingVolume { get; private set; }

            public OperationBalance(StoreReceiptOperation source)
            {
                Source = source;
                RemainingQuantity = source.PackNb;
                RemainingWeight = source.Weight;
                RemainingVolume = source.Volume;
            }

            public decimal GetWeight(long quantity)
            {
                return CalculateWeight(quantity, RemainingQuantity, RemainingWeight);
            }

            public decimal Take(long quantity, decimal weight)
            {
                decimal fraction;
                if (RemainingQuantity > 0)
                    fraction = (decimal)quantity / RemainingQuantity;
                else
                    fraction = weight / RemainingWeight;

                // Assign the final remainder in full to avoid losing volume through rounding.
                var volume = fraction == 1 ? RemainingVolume : decimal.Round(RemainingVolume * fraction, 2, MidpointRounding.AwayFromZero);
                RemainingQuantity -= quantity;
                RemainingWeight -= weight;
                RemainingVolume -= volume;
                return volume;
            }
        }

    }
}
