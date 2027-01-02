using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptDimensionsRevisionToIpas
{
    public static class SendStoreReceiptDimensionsRevisionToIpasMapper
    {
        public static StoreReceiptDimensionsRevisionDto Map(
            StoreReceiptHead receipt,
            StoreReceiptHead parent,
            DateTime date,
            string remark)
        {
            if (receipt.CargoTypeId == CargoTypes.Bulk || receipt.StoreReceiptContainers.Count > 0)
                throw new DomainValidationException("The external dimensions revision service supports general cargo only.");
            var request = new StoreReceiptDimensionsRevisionDto
            {
                WarehouseReceiptNo = parent.IPASStoreReceiptNo,
                TerminalCode = receipt.TerminalCode,
                Date = date,
                Remark = remark
            };
            var discharges = GetDischarges(receipt);
            var rows = GetCargoRows(receipt, parent, discharges);

            foreach (var group in rows.GroupBy(x => x.PreviousGood.Id))
            {
                var item = MapDimensionGroup(group.ToList());
                if (item != null)
                    request.Goods.Add(item);
            }
            if (request.Goods.Count == 0)
                throw new DomainValidationException("There are no dimension changes to submit.");
            return request;
        }

        private static List<StoreReceiptOperation> GetDischarges(StoreReceiptHead receipt)
        {
            var discharges = receipt.StoreReceiptOperations.Where(x => x.Service.Code == ServiceCode.DIS.ToString()).ToList();
            if (discharges.Count == 0 || discharges.Any(x => !x.SourceOperationId.HasValue)
                || discharges.Select(x => x.SourceOperationId).Distinct().Count() != discharges.Count)
                throw new DomainValidationException("The revised discharge rows must identify their previous versions.");
            return discharges;
        }

        private static List<DimensionRow> GetCargoRows(
            StoreReceiptHead receipt, StoreReceiptHead parent, List<StoreReceiptOperation> discharges)
        {
            var rows = new List<DimensionRow>();
            foreach (var operation in discharges)
            {
                var source = parent.StoreReceiptOperations.FirstOrDefault(x => x.Id == operation.SourceOperationId)
                    ?? throw new DomainValidationException("The previous discharge row was not found.");
                if (source.Service.Code != ServiceCode.DIS.ToString()
                    || !source.StoreReceiptGoodId.HasValue
                    || !operation.StoreReceiptGoodId.HasValue)
                    throw new DomainValidationException("The revised and previous operations must identify general cargo discharges.");
                var good = receipt.StoreReceiptGoods.Single(x => x.Id == operation.StoreReceiptGoodId);
                var oldGood = parent.StoreReceiptGoods.Single(x => x.Id == source.StoreReceiptGoodId);
                if (good.CommodityId != oldGood.CommodityId || good.BrandName != oldGood.BrandName)
                    throw new DomainValidationException("The revised and previous goods do not match.");
                if (good.PackageId != oldGood.PackageId
                    || operation.PackNb != source.PackNb
                    || operation.Weight != source.Weight
                    || operation.StoreId != source.StoreId)
                    throw new DomainValidationException("Use the receipt revision service for changes other than dimensions.");
                rows.Add(new DimensionRow(operation, source, good, oldGood));
            }
            return rows;
        }

        private static StoreReceiptDimensionsRevisionGoodDto? MapDimensionGroup(List<DimensionRow> rows)
        {
            var first = rows.First();
            var oldGood = first.PreviousGood;
            var source = first.PreviousOperation;
            if (rows.Any(x => x.PreviousOperation.Width != source.Width
                || x.PreviousOperation.Height != source.Height
                || x.PreviousOperation.Length != source.Length))
                throw new DomainValidationException("The original receipt row has ambiguous source dimensions.");
            if (rows.All(x => x.Operation.Width == source.Width
                && x.Operation.Height == source.Height
                && x.Operation.Length == source.Length))
                return null;
            var destinations = rows.GroupBy(x => new
            {
                x.Good.CommodityId,
                x.Good.PackageId,
                x.Operation.UnitWeight,
                x.Operation.Width,
                x.Operation.Height,
                x.Operation.Length
            }).ToList();
            if (destinations.Count > 1 && oldGood.NetWeight != 0)
                throw new DomainValidationException("The net weight of each split destination is not available in the operation data.");
            var item = new StoreReceiptDimensionsRevisionGoodDto
            {
                SourceGood = MapSourceGood(oldGood, source)
            };
            foreach (var destination in destinations)
            {
                if (!destination.Key.Width.HasValue && !destination.Key.Height.HasValue && !destination.Key.Length.HasValue)
                    throw new DomainValidationException("At least one destination dimension is required.");
                item.Destinations.Add(new StoreReceiptDimensionsRevisionDestinationDto
                {
                    PackageQuantity = destination.Sum(x => x.Operation.PackNb),
                    GrossWeight = destination.Sum(x => x.Operation.Weight),
                    NetWeight = destinations.Count == 1 ? first.Good.NetWeight : 0,
                    Width = destination.Key.Width,
                    Height = destination.Key.Height,
                    Length = destination.Key.Length
                });
            }
            return item;

        }

        private static StoreReceiptDimensionsRevisionSourceGoodDto MapSourceGood(
            StoreReceiptGood oldGood, StoreReceiptOperation source)
        {
            return new StoreReceiptDimensionsRevisionSourceGoodDto
            {
                HsCode = oldGood.Commodity.HsCode,
                BrandName = oldGood.BrandName,
                PackageTypeCode = oldGood.Package.Code,
                PackageQuantity = oldGood.PackNB,
                GrossWeight = oldGood.GrossWeight,
                NetWeight = oldGood.NetWeight,
                Width = source.Width,
                Height = source.Height,
                Length = source.Length,
                IsNonPalletized = oldGood.IsNonPalletized,
                IsDamaged = oldGood.IsDamaged,
                IsDangerous = oldGood.IsDangerous,
                IsVoluminous = oldGood.IsVoluminous,
                IsHeavy = oldGood.IsHeavy
            };
        }

        private sealed class DimensionRow
        {
            public StoreReceiptOperation Operation { get; }
            public StoreReceiptOperation PreviousOperation { get; }
            public StoreReceiptGood Good { get; }
            public StoreReceiptGood PreviousGood { get; }

            public DimensionRow(StoreReceiptOperation operation, StoreReceiptOperation previousOperation,
                StoreReceiptGood good, StoreReceiptGood previousGood)
            {
                Operation = operation;
                PreviousOperation = previousOperation;
                Good = good;
                PreviousGood = previousGood;
            }
        }
    }
}
