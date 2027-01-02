using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Domain.Entities;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptRevisionToIpas
{
    public static class SendStoreReceiptRevisionToIpasMapper
    {
        public static StoreReceiptRevisionDto Map(
            StoreReceiptHead receipt,
            StoreReceiptHead parent,
            DateTime date,
            string remark)
        {
            if (parent.IPASStoreReceiptId == Guid.Empty)
                throw new DomainValidationException("The previous receipt must have an IPAS id.");
            var request = new StoreReceiptRevisionDto
            {
                Id = parent.IPASStoreReceiptId,
                TerminalCode = receipt.TerminalCode,
                Date = date,
                Remark = remark
            };
            var discharges = GetDischarges(receipt);
            var rows = GetCargoRows(receipt, parent, discharges);

            if (receipt.CargoTypeId == CargoTypes.Bulk)
                AddBulkChanges(request, rows);
            else
                AddGeneralCargoChanges(request, rows);

            AddContainers(request, receipt, parent, discharges);

            if (request.GeneralCargoList.Count == 0 && request.ContainerList.Count == 0 && request.BulkList.Count == 0)
                throw new DomainValidationException("There are no changes supported by the receipt revision service. Store changes alone cannot be sent by this service.");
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

        private static List<GeneralCargoRow> GetCargoRows(
            StoreReceiptHead receipt, StoreReceiptHead parent, List<StoreReceiptOperation> discharges)
        {
            var rows = new List<GeneralCargoRow>();
            foreach (var operation in discharges.Where(x => !x.StoreReceiptContainerId.HasValue))
            {
                var source = GetPreviousOperation(parent, operation);
                var good = receipt.StoreReceiptGoods.Single(x => x.Id == operation.StoreReceiptGoodId);
                var oldGood = parent.StoreReceiptGoods.Single(x => x.Id == source.StoreReceiptGoodId);
                if (good.CommodityId != oldGood.CommodityId || good.BrandName != oldGood.BrandName)
                    throw new DomainValidationException("The revised and previous goods do not match.");
                rows.Add(new GeneralCargoRow(operation, source, good, oldGood));
            }

            return rows;
        }

        private static void AddContainers(
            StoreReceiptRevisionDto request,
            StoreReceiptHead receipt,
            StoreReceiptHead parent,
            List<StoreReceiptOperation> discharges)
        {
            foreach (var group in discharges.Where(x => x.StoreReceiptContainerId.HasValue).GroupBy(x => x.StoreReceiptContainerId))
            {
                var operations = group.ToList();
                var previousOperations = operations.Select(x => GetPreviousOperation(parent, x)).ToList();
                AddContainerChanges(request, receipt, parent, operations, previousOperations);
            }
        }

        private static StoreReceiptOperation GetPreviousOperation(StoreReceiptHead parent, StoreReceiptOperation operation)
        {
            var previous = parent.StoreReceiptOperations.FirstOrDefault(x => x.Id == operation.SourceOperationId)
                ?? throw new DomainValidationException("The previous discharge row was not found.");
            if (previous.Service.Code != ServiceCode.DIS.ToString())
                throw new DomainValidationException("The source operation must be a discharge.");
            return previous;
        }

        private static void AddBulkChanges(StoreReceiptRevisionDto request, List<GeneralCargoRow> rows)
        {
            foreach (var group in rows.GroupBy(x => x.Good.CommodityId))
            {
                var first = group.First();
                var good = first.Good;
                var oldGoods = group.Select(x => x.PreviousGood).DistinctBy(x => x.Id).ToList();
                var oldGood = oldGoods.First();
                if (oldGoods.Any(x => x.IsDangerous != oldGood.IsDangerous || x.DangerousNotNoticed != oldGood.DangerousNotNoticed))
                    throw new DomainValidationException("The previous bulk rows have conflicting cargo specifications.");
                var weight = group.Sum(x => x.Operation.Weight);
                var volume = group.Sum(x => x.Operation.Volume);
                if (weight == oldGoods.Sum(x => x.GrossWeight) && volume == oldGoods.Sum(x => x.Volume))
                    continue;
                request.BulkList.Add(new StoreReceiptRevisionBulkDto
                {
                    Good = new StoreReceiptRevisionBulkGoodDto
                    {
                        HsCode = good.Commodity.HsCode,
                        Description = good.Commodity.Name,
                        Weight = weight,
                        Volume = volume,
                        IsDangerous = good.IsDangerous,
                        DangerousNotNoticed = good.DangerousNotNoticed,
                        Remark = good.Remark,
                        DangerousSpecification = MapDangerousSpecification(good.DangerousCode, good.Classification, good.IgnitionTemperature, good.IgnitionTemperatureUnit)
                    },
                    Source = new StoreReceiptRevisionBulkSourceDto
                    {
                        HsCode = oldGood.Commodity.HsCode,
                        Description = oldGood.Commodity.Name,
                        IsDangerous = oldGood.IsDangerous,
                        DangerousNotNoticed = oldGood.DangerousNotNoticed
                    }
                });
            }
        }

        private static void AddGeneralCargoChanges(StoreReceiptRevisionDto request, List<GeneralCargoRow> rows)
        {
            foreach (var group in rows.GroupBy(x => new { x.Good.CommodityId, x.Good.PackageId, x.Operation.UnitWeight }))
            {
                var first = group.First();
                var oldGoods = group.Select(x => x.PreviousGood).DistinctBy(x => x.Id).ToList();
                var oldGood = first.PreviousGood;
                ValidateGeneralCargoGroup(group.ToList(), oldGoods, rows);

                var current = MapGood(first.Good, first.Operation);
                current.PackageQuantity = group.Sum(x => x.Operation.PackNb);
                current.GrossWeight = group.Sum(x => x.Operation.Weight);
                current.NetWeight = oldGoods.Sum(x => x.NetWeight);
                var previous = MapOriginalGood(oldGood, first.PreviousOperation);
                previous.PackageQuantity = oldGoods.Sum(x => x.PackNB);
                previous.GrossWeight = oldGoods.Sum(x => x.GrossWeight);
                previous.NetWeight = oldGoods.Sum(x => x.NetWeight);
                if (HasChanges(current, previous))
                    request.GeneralCargoList.Add(new StoreReceiptRevisionCargoDto
                    {
                        Good = current,
                        Source = MapSource(previous)
                    });
            }
        }

        private static void ValidateGeneralCargoGroup(
            List<GeneralCargoRow> group, List<StoreReceiptGood> oldGoods, List<GeneralCargoRow> rows)
        {
            var first = group.First();
            var oldGood = first.PreviousGood;
            if (oldGoods.Any(x => x.PackageId != oldGood.PackageId || x.BrandName != oldGood.BrandName
                || x.NoBrandName != oldGood.NoBrandName || x.IsDangerous != oldGood.IsDangerous
                || x.IsDamaged != oldGood.IsDamaged || x.IsNonPalletized != oldGood.IsNonPalletized
                || x.IsVoluminous != oldGood.IsVoluminous || x.IsHeavy != oldGood.IsHeavy))
                throw new DomainValidationException("The original receipt rows have conflicting cargo specifications.");
            if (group.Any(x => x.Operation.Width != first.Operation.Width
                || x.Operation.Height != first.Operation.Height
                || x.Operation.Length != first.Operation.Length))
                throw new DomainValidationException("Use the dimensions revision service to split cargo into different dimensions.");
            if (group.Any(x => x.PreviousOperation.Width != first.PreviousOperation.Width
                || x.PreviousOperation.Height != first.PreviousOperation.Height
                || x.PreviousOperation.Length != first.PreviousOperation.Length))
                throw new DomainValidationException("The original receipt row has ambiguous source dimensions.");
            var relatedGroupCount = rows.Where(x => x.PreviousGood.Id == first.PreviousGood.Id)
                .Select(x => new { x.Good.CommodityId, x.Good.PackageId, x.Operation.UnitWeight }).Distinct().Count();
            if (relatedGroupCount > 1 && first.PreviousGood.NetWeight != 0)
                throw new DomainValidationException("The net weight of each grouped cargo row is not available in the operation data.");
        }

        private static StoreReceiptRevisionGoodDto MapOriginalGood(StoreReceiptGood good, StoreReceiptOperation operation)
        {
            var result = MapGood(good, operation);
            result.PackageQuantity = good.PackNB;
            result.GrossWeight = good.GrossWeight;
            result.NetWeight = good.NetWeight;
            result.IsNonPalletized = good.IsNonPalletized;
            result.IsDamaged = good.IsDamaged;
            result.IsVoluminous = good.IsVoluminous;
            result.IsDangerous = good.IsDangerous;
            return result;
        }

        private static void AddContainerChanges(StoreReceiptRevisionDto request,
            StoreReceiptHead receipt, StoreReceiptHead parent, List<StoreReceiptOperation> operations, List<StoreReceiptOperation> previousOperations)
        {
            var operation = operations.First();
            var source = previousOperations.First();
            if (previousOperations.Any(x => x.StoreReceiptContainerId != source.StoreReceiptContainerId)
                || operations.Any(x => x.Width != operation.Width || x.Height != operation.Height || x.Length != operation.Length))
                throw new DomainValidationException("Container discharge rows must identify consistent cargo dimensions and unit weight.");
            var container = receipt.StoreReceiptContainers.Single(x => x.Id == operation.StoreReceiptContainerId);
            var oldContainer = parent.StoreReceiptContainers.Single(x => x.Id == source.StoreReceiptContainerId);
            if (container.ContainerId != oldContainer.ContainerId)
                throw new DomainValidationException("The revised and previous containers do not match.");
            if (container.StoreReceiptContainerGoods.Count != oldContainer.StoreReceiptContainerGoods.Count
                || container.StoreReceiptContainerGoods.Any(x => !x.SourceGoodId.HasValue)

                    || container.StoreReceiptContainerGoods.Select(x => x.SourceGoodId).Distinct().Count() != container.StoreReceiptContainerGoods.Count)
                throw new DomainValidationException("The copied container goods must identify their previous versions.");
            var deltas = GetContainerGoodDeltas(receipt, parent, operations, previousOperations, oldContainer);
            var result = new StoreReceiptRevisionContainerDto { ContainerNo = container.Container.No };
            if (operations.Select(x => x.UnitWeight).Distinct().Count() > 1)
            {
                result.GoodList = MapContainerUnitWeightGroups(operations, container, oldContainer, source);
                request.ContainerList.Add(result);
                return;
            }
            foreach (var good in container.StoreReceiptContainerGoods)
            {
                var oldGood = oldContainer.StoreReceiptContainerGoods.FirstOrDefault(x => x.Id == good.SourceGoodId)
                    ?? throw new DomainValidationException("The previous container good was not found.");
                if (good.CommodityId != oldGood.CommodityId || good.BrandName != oldGood.BrandName)
                    throw new DomainValidationException("The revised and previous container goods do not match.");
                var quantity = oldGood.PackNB;
                var weight = oldGood.GrossWeight;
                if (deltas.TryGetValue(oldGood.Id, out var delta))
                {
                    quantity += delta.Quantity;
                    weight += delta.Weight;
                }
                if (quantity < 0 || weight < 0)
                    throw new DomainValidationException("The revised container good quantity or weight cannot be negative.");
                var current = MapContainerGood(good, container, operation, quantity, weight);
                var previous = MapContainerGood(oldGood, oldContainer, source, oldGood.PackNB, oldGood.GrossWeight);
                if (HasChanges(current, previous))
                    result.GoodList.Add(new StoreReceiptRevisionCargoDto
                    {
                        Good = current,
                        Source = MapSource(previous)
                    });
            }
            if (result.GoodList.Count > 0)
                request.ContainerList.Add(result);
        }

        private static List<StoreReceiptRevisionCargoDto> MapContainerUnitWeightGroups(
            List<StoreReceiptOperation> operations,
            StoreReceiptContainer container,
            StoreReceiptContainer oldContainer,
            StoreReceiptOperation source)
        {
            var goods = new List<StoreReceiptRevisionCargoDto>();
            if (container.StoreReceiptContainerGoods.Count != 1)
                throw new DomainValidationException("The container data does not identify each good's share of multiple unit-weight groups.");
            var onlyGood = container.StoreReceiptContainerGoods.Single();
            var previousGood = oldContainer.StoreReceiptContainerGoods.Single(x => x.Id == onlyGood.SourceGoodId);
            if (previousGood.NetWeight != 0)
                throw new DomainValidationException("The net weight of each unit-weight group is not available in the operation data.");
            foreach (var group in operations.GroupBy(x => x.UnitWeight))
            {
                var current = MapContainerGood(onlyGood, container, group.First(), group.Sum(x => x.PackNb), group.Sum(x => x.Weight));
                var previous = MapContainerGood(previousGood, oldContainer, source, previousGood.PackNB, previousGood.GrossWeight);
                goods.Add(new StoreReceiptRevisionCargoDto
                {
                    Good = current,
                    Source = MapSource(previous)
                });
            }
            return goods;
        }

        private static Dictionary<Guid, ContainerGoodDelta> GetContainerGoodDeltas(
            StoreReceiptHead receipt,
            StoreReceiptHead parent,
            List<StoreReceiptOperation> operations,
            List<StoreReceiptOperation> previousOperations,
            StoreReceiptContainer oldContainer)
        {
            var dischargeIds = operations.Select(x => x.Id).ToHashSet();
            var sourceIds = previousOperations.Select(x => x.Id).ToHashSet();
            var deltas = new Dictionary<Guid, ContainerGoodDelta>();
            foreach (var entry in receipt.StoreReceiptOperations.Where(x => x.ParentId.HasValue
                && dischargeIds.Contains(x.ParentId.Value)
                && x.Service.Code == ServiceCode.STRG.ToString()))
            {
                var oldEntry = parent.StoreReceiptOperations.FirstOrDefault(x => x.Id == entry.SourceOperationId)
                    ?? throw new DomainValidationException("The previous container entry was not found.");
                if (!oldEntry.ParentId.HasValue || !sourceIds.Contains(oldEntry.ParentId.Value))
                    throw new DomainValidationException("The previous entry does not belong to the previous discharge.");
                var quantity = entry.PackNb - oldEntry.PackNb;
                var weight = entry.Weight - oldEntry.Weight;
                if (quantity == 0 && weight == 0)
                    continue;
                if (!entry.SourceContainerGoodId.HasValue
                    || !oldContainer.StoreReceiptContainerGoods.Any(x => x.Id == entry.SourceContainerGoodId))
                    throw new DomainValidationException("A changed container entry must identify the previous container good.");
                var goodId = entry.SourceContainerGoodId.Value;
                if (!deltas.TryGetValue(goodId, out var delta))
                {
                    delta = new ContainerGoodDelta();
                    deltas.Add(goodId, delta);
                }
                delta.Quantity += quantity;
                delta.Weight += weight;
            }
            if (deltas.Values.Sum(x => x.Quantity) != operations.Sum(x => x.PackNb) - previousOperations.Sum(x => x.PackNb)
                || deltas.Values.Sum(x => x.Weight) != operations.Sum(x => x.Weight) - previousOperations.Sum(x => x.Weight))
                throw new DomainValidationException("The container entry revisions do not match the discharge revision.");
            return deltas;
        }

        private static StoreReceiptRevisionGoodDto MapGood(StoreReceiptGood good, StoreReceiptOperation operation)
        {
            return new StoreReceiptRevisionGoodDto
            {
                HsCode = good.Commodity.HsCode,
                Description = good.Commodity.Name,
                BrandName = good.BrandName,
                NoBrandName = good.NoBrandName,
                PackageTypeCode = good.Package.Code,
                PackageType = good.Package.Name,
                PackageQuantity = operation.PackNb,
                GrossWeight = operation.Weight,
                NetWeight = good.NetWeight,
                IsNonPalletized = operation.IsNonPalletized,
                IsDamaged = operation.IsDamaged,
                Width = operation.Width,
                Height = operation.Height,
                Length = operation.Length,
                IsVoluminous = operation.IsVoluminous,
                IsHeavy = good.IsHeavy,
                IsDangerous = operation.IsDangerous,
                DangerousNotNoticed = good.DangerousNotNoticed,
                Remark = good.Remark,
                DangerousSpecification = MapDangerousSpecification(good.DangerousCode, good.Classification, good.IgnitionTemperature, good.IgnitionTemperatureUnit)
            };
        }

        private static StoreReceiptRevisionGoodDto MapContainerGood(StoreReceiptContainerGood good,
            StoreReceiptContainer container, StoreReceiptOperation operation, decimal quantity, decimal weight)
        {
            return new StoreReceiptRevisionGoodDto
            {
                HsCode = good.Commodity.HsCode,
                Description = good.Commodity.Name,
                BrandName = good.BrandName,
                NoBrandName = good.NoBrandName,
                PackageTypeCode = good.Package.Code,
                PackageType = good.Package.Name,
                PackageQuantity = quantity,
                GrossWeight = weight,
                NetWeight = good.NetWeight,
                IsNonPalletized = operation.IsNonPalletized,
                IsDamaged = operation.IsDamaged,
                Width = operation.Width,
                Height = operation.Height,
                Length = operation.Length,
                IsVoluminous = operation.IsVoluminous,
                IsHeavy = good.IsHeavy,
                IsDangerous = operation.IsDangerous,
                DangerousNotNoticed = good.DangerousNotNoticed,
                Remark = container.Remark,
                DangerousSpecification = MapDangerousSpecification(container.DangerousCode, container.Classification, container.IgnitionTemperature, container.IgnitionTemperatureUnit)
            };
        }

        private static StoreReceiptRevisionSourceDto MapSource(StoreReceiptRevisionGoodDto good)
        {
            return new StoreReceiptRevisionSourceDto
            {
                HsCode = good.HsCode,
                Description = good.Description,
                BrandName = good.BrandName,
                NoBrandName = good.NoBrandName,
                PackageTypeCode = good.PackageTypeCode,
                GrossWeight = good.GrossWeight,
                NetWeight = good.NetWeight,
                IsNonPalletized = good.IsNonPalletized,
                IsDamaged = good.IsDamaged,
                Width = good.Width,
                Height = good.Height,
                Length = good.Length,
                IsVoluminous = good.IsVoluminous,
                IsHeavy = good.IsHeavy,
                IsDangerous = good.IsDangerous,
                DangerousNotNoticed = good.DangerousNotNoticed
            };
        }

        private static bool HasChanges(StoreReceiptRevisionGoodDto current, StoreReceiptRevisionGoodDto previous)
        {
            return current.PackageTypeCode != previous.PackageTypeCode || current.PackageQuantity != previous.PackageQuantity
                || current.GrossWeight != previous.GrossWeight || current.NetWeight != previous.NetWeight
                || current.Width != previous.Width || current.Height != previous.Height || current.Length != previous.Length;
        }

        private static StoreReceiptRevisionDangerousSpecificationDto MapDangerousSpecification(string code, string classification, decimal temperature, string unit)
        {
            return new StoreReceiptRevisionDangerousSpecificationDto
            {
                DangerousCode = code,
                Classification = classification,
                IgnitionTemperature = temperature,
                IgnitionTemperatureUnit = unit
            };
        }

        private sealed class GeneralCargoRow
        {
            public StoreReceiptOperation Operation { get; }
            public StoreReceiptOperation PreviousOperation { get; }
            public StoreReceiptGood Good { get; }
            public StoreReceiptGood PreviousGood { get; }

            public GeneralCargoRow(StoreReceiptOperation operation, StoreReceiptOperation previousOperation,
                StoreReceiptGood good, StoreReceiptGood previousGood)
            {
                Operation = operation;
                PreviousOperation = previousOperation;
                Good = good;
                PreviousGood = previousGood;
            }
        }

        private sealed class ContainerGoodDelta
        {
            public decimal Quantity { get; set; }
            public decimal Weight { get; set; }
        }
    }
}
