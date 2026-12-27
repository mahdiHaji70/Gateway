using FluentValidation;
using TDM.Application.Doc.Declarations.Commands.CreateDeclarationWithDetails;
using TDM.Application.Doc.ThroughTransports.DTOs;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportLandThroughTransport
{
    internal static class ImportLandThroughTransportMapper
    {
        public static CreateDeclarationWithDetailsCommand MapDeclaration(ThroughTransportDto agreement, ThroughTransport transport, Guid trafficId)
        {
            var items = transport.ThroughTransportGoods.Select(good => MapGood(good, transport.CargoTypeId)).ToList();
            foreach (var container in transport.ThroughTransportContainers)
                items.AddRange(MapContainer(container));

            return new CreateDeclarationWithDetailsCommand
            {
                Number = agreement.No.Trim(),
                Date = agreement.Date,
                StartDate = agreement.FromDate,
                EndDate = agreement.ToDate,
                TerminalCode = agreement.TerminalCode.Trim(),
                ConsigneeId = transport.CargoOwnerId,
                ConsigneerepId = transport.CargoOwnerRepId,
                TrafficId = trafficId,
                Description = agreement.CustomsProcedure,
                DeclarationItems = items
            };
        }

        private static CreateDeclarationItemCommand MapGood(ThroughTransportGood good, Guid cargoTypeId)
        {
            return new CreateDeclarationItemCommand
            {
                Quantity = ToQuantity(good.PackageQuantity),
                GrossWeight = good.GrossWeight,
                NetWeight = good.NetWeight,
                CommodityId = good.CommodityId,
                PackageId = good.PackageId,
                CargoTypeId = cargoTypeId
            };
        }

        private static IEnumerable<CreateDeclarationItemCommand> MapContainer(ThroughTransportContainer container)
        {
            var groups = container.ThroughTransportContainerGoods.GroupBy(good => new { good.CommodityId, good.PackageId });
            foreach (var group in groups)
            {
                yield return new CreateDeclarationItemCommand
                {
                    Quantity = ToQuantity(group.Sum(good => good.PackageQuantity)),
                    GrossWeight = group.Sum(good => good.Weight),
                    // The agreement's container goods do not include a net weight.
                    NetWeight = 0,
                    CommodityId = group.Key.CommodityId,
                    PackageId = group.Key.PackageId,
                    CargoTypeId = CargoTypes.Container,
                    DeclarationContainers = new List<CreateDeclarationContainerCommand>
                    {
                        new CreateDeclarationContainerCommand
                        {
                            ContainerId = container.ContainerId,
                            DeclarationContainerGoods = group.Select(MapContainerGood).ToList()
                        }
                    }
                };
            }
        }

        private static CreateDeclarationContainerGoodCommand MapContainerGood(ThroughTransportContainerGood good)
        {
            return new CreateDeclarationContainerGoodCommand
            {
                Quantity = ToQuantity(good.PackageQuantity),
                Weight = good.Weight,
                Description = good.Description,
                CommodityId = good.CommodityId,
                PackageId = good.PackageId
            };
        }

        private static long ToQuantity(decimal quantity)
        {
            if (quantity < 0 || quantity > long.MaxValue || decimal.Truncate(quantity) != quantity)
                throw new ValidationException("Declaration package quantities must be non-negative whole numbers within the Int64 range.");

            return (long)quantity;
        }

        public static CreateThroughTransportCommand MapAgreement(ThroughTransportDto agreement, Guid cargoTypeId)
        {
            var cargoGoods = (agreement.CargoList ?? Enumerable.Empty<ThroughTransportCargoDto>())
                .Select(MapCargoGood);
            var bulkGoods = (agreement.BulkList ?? Enumerable.Empty<ThroughTransportBulkDto>())
                .Select(MapBulkGood);

            return new CreateThroughTransportCommand
            {
                TerminalCode = agreement.TerminalCode.Trim(),
                IpasThroughTransportId = agreement.Id,
                No = agreement.No.Trim(),
                CargoTypeId = cargoTypeId,
                CargoOwnerNationalId = agreement.CargoOwnerIdNumber,
                CargoOwnerRepNationalId = agreement.CargoOwnerRepIdNumber,
                ArrivalTypeCode = ((int)ArrivalTypeCode.LandSide).ToString(),
                Port = agreement.Port,
                IssueDate = agreement.Date,
                FromDate = agreement.FromDate,
                ToDate = agreement.ToDate,
                CustomsProcedureCode = agreement.CustomsProcedureCode,
                CustomsProcedure = agreement.CustomsProcedure,
                CountryOriginCode = agreement.CountryOriginCode,
                CityOriginCode = agreement.CityOriginCode,
                CountryDestinationCode = agreement.CountryDestinationCode,
                VoyageNoticeNo = string.Empty,
                ArrivalVoyageNo = string.Empty,
                VoyageShippingAgentNationalId = string.Empty,
                ThroughTransportGoods = cargoGoods.Concat(bulkGoods).ToList(),
                ThroughTransportContainers = (agreement.ContainerList ?? Enumerable.Empty<ThroughTransportContainerDto>())
                    .Select(MapAgreementContainer).ToList()
            };
        }

        private static CreateThroughTransportGoodCommand MapCargoGood(ThroughTransportCargoDto good)
        {
            return new CreateThroughTransportGoodCommand
            {
                HSCode = good.HsCode,
                PackageCode = good.PackageTypeCode,
                Description = good.Description,
                GrossWeight = good.GrossWeight,
                NetWeight = good.NetWeight,
                PackageQuantity = good.PackageQuantity
            };
        }

        private static CreateThroughTransportGoodCommand MapBulkGood(ThroughTransportBulkDto good)
        {
            return new CreateThroughTransportGoodCommand
            {
                HSCode = good.HsCode,
                PackageCode = "VL",
                Description = good.Description,
                GrossWeight = good.Weight,
                NetWeight = good.Weight,
                Volume = good.Volume
            };
        }

        private static CreateThroughTransportContainerCommand MapAgreementContainer(ThroughTransportContainerDto container)
        {
            return new CreateThroughTransportContainerCommand
            {
                ContainerNo = container.ContainerNo,
                ContainerTypeAndSizeCode = container.ContainerTypeAndSizeCode,
                ThroughTransportContainerGoods = (container.Goods ?? Enumerable.Empty<ThroughTransportGoodDto>())
                    .Select(MapAgreementContainerGood).ToList()
            };
        }

        private static CreateThroughTransportContainerGoodCommand MapAgreementContainerGood(ThroughTransportGoodDto good)
        {
            return new CreateThroughTransportContainerGoodCommand
            {
                HSCode = good.HsCode,
                PackageCode = good.PackageTypeCode,
                Description = good.Description,
                Weight = good.Weight,
                PackageQuantity = good.PackageQuantity
            };
        }
    }
}
