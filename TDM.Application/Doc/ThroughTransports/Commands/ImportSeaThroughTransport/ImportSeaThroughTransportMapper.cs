using TDM.Application.Doc.Manifests.Commands.CreateManifest;
using TDM.Application.Doc.Manifests.DTOs;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;
using TDM.Application.Doc.ThroughTransports.DTOs;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportSeaThroughTransport
{
    internal static class ImportSeaThroughTransportMapper
    {
        public static CreateManifestCommand MapManifest(ManifestDto manifest)
        {
            return new CreateManifestCommand
            {
                ExternalManifestId = manifest.ExternalManifestId,
                SerialNo = manifest.SerialNo,
                ManifestRegistrationNumber = manifest.ManifestRegistrationNumber,
                VoyageNo = manifest.VoyageNo.Trim(),
                NoticeNo = manifest.NoticeNo.Trim(),
                ETA = manifest.ETA,
                ETD = manifest.ETD,
                ShipLine = manifest.ShipLine,
                ShipAgent = manifest.ShipAgent,
                VesselName = manifest.VesselName,
                Imo = manifest.Imo,
                TerminalCode = manifest.TerminalCode.Trim(),
                ManifestItems = (manifest.ManifestItems ?? Enumerable.Empty<ManifestItemDto>())
                    .Select(MapManifestItem).ToList()
            };
        }

        private static CreateManifestItemCommand MapManifestItem(ManifestItemDto item)
        {
            return new CreateManifestItemCommand
            {
                ManifestItemNo = item.ManifestItemNo,
                ManifestNo = item.ManifestNo,
                Consignor = item.Consignor,
                ShipLine = item.ShipLine,
                TrafficCode = item.TrafficCode,
                ConsigneeNationalId = item.ConsigneeNationalId,
                ShipAgentNationalId = item.ShipAgentNationalId,
                CargoTypeId = item.CargoTypeId,
                IpasItemId = item.IpasItemId,
                ManifestGoods = (item.ManifestGoods ?? Enumerable.Empty<ManifestGoodDto>())
                    .Select(MapManifestGood).ToList(),
                ManifestContainers = (item.ManifestContainers ?? Enumerable.Empty<ManifestContainerDto>())
                    .Select(MapManifestContainer).ToList()
            };
        }

        private static CreateManifestGoodCommand MapManifestGood(ManifestGoodDto good)
        {
            return new CreateManifestGoodCommand
            {
                PackNb = good.PackNb,
                GrossWeight = good.GrossWeight,
                NetWeight = good.NetWeight,
                Volume = good.Volume,
                BrandName = good.BrandName,
                Description = good.Description,
                HSCode = good.HSCode,
                PackageCode = good.PackageCode
            };
        }

        private static CreateManifestContainerCommand MapManifestContainer(ManifestContainerDto container)
        {
            return new CreateManifestContainerCommand
            {
                ContainerNo = container.ContainerNo,
                ContainerTypeAndSizeCode = container.ContainerTypeAndSizeCode,
                BillOfLadingId = container.BillOfLadingId,
                SealNumber = container.SealNumber,
                DangerousCode = container.DangerousCode,
                Classification = container.Classification,
                IgnitionTemperature = container.IgnitionTemperature,
                IgnitionTemperatureUnit = container.IgnitionTemperatureUnit,
                ManifestContainerGoods = (container.ManifestContainerGoods ?? Enumerable.Empty<ManifestContainerGoodDto>())
                    .Select(MapManifestContainerGood).ToList()
            };
        }

        private static CreateManifestContainerGoodCommand MapManifestContainerGood(ManifestContainerGoodDto good)
        {
            return new CreateManifestContainerGoodCommand
            {
                PackNb = good.PackNb,
                GrossWeight = good.GrossWeight,
                NetWeight = good.NetWeight ?? 0,
                HSCode = good.HSCode,
                PackageCode = good.PackageCode
            };
        }

        public static CreateThroughTransportCommand MapAgreement(ThroughTransportDto agreement, ManifestItemDto manifestItem)
        {
            var billOfLadingId = manifestItem.IpasItemId;
            var cargoGoods = (agreement.CargoList ?? Enumerable.Empty<ThroughTransportCargoDto>())
                .Select(good => MapCargoGood(good, billOfLadingId));
            var bulkGoods = (agreement.BulkList ?? Enumerable.Empty<ThroughTransportBulkDto>())
                .Select(good => MapBulkGood(good, billOfLadingId));

            return new CreateThroughTransportCommand
            {
                TerminalCode = agreement.TerminalCode.Trim(),
                IpasThroughTransportId = agreement.Id,
                No = agreement.No.Trim(),
                CargoTypeId = manifestItem.CargoTypeId,
                CargoOwnerNationalId = agreement.CargoOwnerIdNumber,
                CargoOwnerRepNationalId = agreement.CargoOwnerRepIdNumber,
                ArrivalTypeCode = ((int)ArrivalTypeCode.MarineSide).ToString(),
                Port = agreement.Port,
                IssueDate = agreement.Date,
                FromDate = agreement.FromDate,
                ToDate = agreement.ToDate,
                CustomsProcedureCode = agreement.CustomsProcedureCode,
                CustomsProcedure = agreement.CustomsProcedure,
                CountryOriginCode = agreement.CountryOriginCode,
                CityOriginCode = agreement.CityOriginCode,
                CountryDestinationCode = agreement.CountryDestinationCode,
                VoyageNoticeNo = agreement.VoyageNoticeNo?.Trim() ?? string.Empty,
                ArrivalVoyageNo = agreement.ArrivalVoyageNo?.Trim() ?? string.Empty,
                VoyageShippingAgentNationalId = agreement.VoyageShippingAgentIdNumber,
                ThroughTransportGoods = cargoGoods.Concat(bulkGoods).ToList(),
                ThroughTransportContainers = (agreement.ContainerList ?? Enumerable.Empty<ThroughTransportContainerDto>())
                    .Select(container => MapAgreementContainer(container, billOfLadingId)).ToList()
            };
        }

        private static CreateThroughTransportGoodCommand MapCargoGood(ThroughTransportCargoDto good, Guid? billOfLadingId)
        {
            return new CreateThroughTransportGoodCommand
            {
                BillOfLadingId = billOfLadingId,
                HSCode = good.HsCode,
                PackageCode = good.PackageTypeCode,
                Description = good.Description,
                GrossWeight = good.GrossWeight,
                NetWeight = good.NetWeight,
                PackageQuantity = good.PackageQuantity
            };
        }

        private static CreateThroughTransportGoodCommand MapBulkGood(ThroughTransportBulkDto good, Guid? billOfLadingId)
        {
            return new CreateThroughTransportGoodCommand
            {
                BillOfLadingId = billOfLadingId,
                HSCode = good.HsCode,
                PackageCode = "VL",
                Description = good.Description,
                GrossWeight = good.Weight,
                NetWeight = good.Weight,
                Volume = good.Volume
            };
        }

        private static CreateThroughTransportContainerCommand MapAgreementContainer(ThroughTransportContainerDto container, Guid? billOfLadingId)
        {
            return new CreateThroughTransportContainerCommand
            {
                BillOfLadingId = billOfLadingId,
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
