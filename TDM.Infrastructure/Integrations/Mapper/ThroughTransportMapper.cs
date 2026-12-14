using TDM.Application.Doc.ThroughTransports.DTOs;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Mapper
{
    public static class ThroughTransportMapper
    {
        public static ThroughTransportDto Map(ThroughTransportResponse source)
        {
            return new ThroughTransportDto
            {
                TerminalCode = source.TerminalCode,
                Id = source.Id,
                No = source.No,
                TypeId = source.TypeId,
                Type = source.Type,
                Port = source.Port,
                Date = source.Date,
                FromDate = source.FromDate,
                ToDate = source.ToDate,
                CustomsProcedureCode = source.CustomsProcedureCode,
                CustomsProcedure = source.CustomsProcedure,
                CountryOrigin = source.CountryOrigin,
                CountryOriginCode = source.CountryOriginCode,
                CityOrigin = source.CityOrigin,
                CityOriginCode = source.CityOriginCode,
                CountryDestinationCode = source.CountryDestinationCode,
                CountryDestination = source.CountryDestination,
                CargoOwnerName = source.CargoOwnerName,
                CargoOwnerIdNumber = source.CargoOwnerIdNumber,
                CargoOwnerType = source.CargoOwnerType,
                CargoOwnerTypeName = source.CargoOwnerTypeName,
                CargoOwnerRepName = source.CargoOwnerRepName,
                CargoOwnerRepIdNumber = source.CargoOwnerRepIdNumber,
                CargoOwnerRepType = source.CargoOwnerRepType,
                CargoOwnerRepTypeName = source.CargoOwnerRepTypeName,
                State = source.State,
                VoyageNoticeNo = source.VoyageNoticeNo,
                ArrivalVoyageNo = source.ArrivalVoyageNo,
                VoyageShippingAgentIdNumber = source.VoyageShippingAgentIdNumber,
                BulkList = source.BulkList.Select(Map).ToList(),
                CargoList = source.CargoList.Select(Map).ToList(),
                ContainerList = source.ContainerList.Select(Map).ToList(),
            };
        }

        public static ThroughTransportBulkDto Map(ThroughTransportBulkResponse source)
        {
            return new ThroughTransportBulkDto
            {
                HsCode = source.HsCode,
                Description = source.Description,
                Weight = source.Weight,
                Volume = source.Volume,
            };
        }

        public static ThroughTransportCargoDto Map(ThroughTransportCargoResponse source)
        {
            return new ThroughTransportCargoDto
            {
                HsCode = source.HsCode,
                Description = source.Description,
                GrossWeight = source.GrossWeight,
                NetWeight = source.NetWeight,
                PackageType = source.PackageType,
                PackageTypeCode = source.PackageTypeCode,
                PackageQuantity = source.PackageQuantity,
            };
        }

        public static ThroughTransportContainerDto Map(ThroughTransportContainerResponse source)
        {
            return new ThroughTransportContainerDto
            {
                ContainerNo = source.ContainerNo,
                ContainerTypeAndSize = source.ContainerTypeAndSize,
                ContainerTypeAndSizeCode = source.ContainerTypeAndSizeCode,
                Goods = source.Goods.Select(Map).ToList(),
            };
        }

        public static ThroughTransportGoodDto Map(ThroughTransportGoodResponse source)
        {
            return new ThroughTransportGoodDto
            {
                HsCode = source.HsCode,
                PackageTypeCode = source.PackageTypeCode,
                Description = source.Description,
                PackageQuantity = source.PackageQuantity,
                Weight = source.Weight,
            };
        }

        public static List<ThroughTransportDto> Map(List<ThroughTransportResponse> source)
        {
            return source.Select(Map).ToList();
        }
    }
}
