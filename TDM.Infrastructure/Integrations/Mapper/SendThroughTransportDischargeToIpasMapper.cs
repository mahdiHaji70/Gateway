using System;
using System.Collections.Generic;
using System.Linq;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas;
using TDM.Domain.Enums;
using TDM.Infrastructure.Integrations.Requests;

namespace TDM.Infrastructure.Integrations.Mapper
{
    public static class SendThroughTransportDischargeToIpasMapper
    {
        public static SendThroughTransportDischargeToIpasDto Map(SendThroughTransportDischargeToIpasRequest request)
        {
            return new SendThroughTransportDischargeToIpasDto
            {
                Id = request.Id,
                Date = request.DischargeDate,
                VoyageNoticeNo = request.VoyageNoticeNo,
                TerminalCode = request.TerminalCode,
                BillOfLadingId = request.BillOfLadingId.ToString(),
                TallyMan = "TO DO",
                CarrierIdNumber = "TO DO",
                CarrierType = 1,
                CarrierEmptyWeight = 1000m,
                CarrierFullWeight = request.Weight + 1000m,
                GateInDateTime = request.DischargeDate,
                GateOutDateTime = request.DischargeDate,
                IsFullyDischargedNoticed = false,
                Remark = "TO DO",

                GeneralCargoList = request.CargoTypeId == CargoTypes.GeneralCargo
                    ? new List<GeneralCargoThroughTransportDischargeToIpasDto> { MapToGeneralCargo(request) }
                    : new List<GeneralCargoThroughTransportDischargeToIpasDto>(),

                BulkList = request.CargoTypeId == CargoTypes.Bulk
                    ? new List<BulkThroughTransportDischargeToIpasDto> { MapToBulk(request) }
                    : new List<BulkThroughTransportDischargeToIpasDto>(),

                ContainerList = request.CargoTypeId == CargoTypes.Container
                    ? new List<ContainerThroughTransportDischargeToIpasDto> { MapToContainer(request) }
                    : new List<ContainerThroughTransportDischargeToIpasDto>()
            };
        }

        private static GeneralCargoThroughTransportDischargeToIpasDto MapToGeneralCargo(SendThroughTransportDischargeToIpasRequest request)
        {
            return new GeneralCargoThroughTransportDischargeToIpasDto
            {
                HsCode = request.HSCode,
                Description = request.CommodityName,
                BrandName = "TO DO",
                PackageTypeCode = request.PackageCode,
                PackageType = request.PackageCode,
                PackageQuantity = request.PackNB,
                GrossWeight = request.Weight,
                NetWeight = request.Weight,
                IsNonPalletized = request.IsNonPalletized,
                IsDamaged = request.IsDamaged,
                Width = request.Width,
                Height = request.Height,
                Length = request.Length,
                IsVoluminous = request.IsVoluminous,
                IsHeavy = false,
                NoBrandName = true,
                Remark = "TO DO",
                IsDangerous = request.IsDangerous,
                DangerousNotNoticed = false,
                DangerousSpecification = new DangerousSpecificationThroughTransportDischargeToIpasDto
                {
                    DangerousCode = request.DangerousCode ?? string.Empty,
                    Classification = request.Classification ?? string.Empty,
                    IgnitionTemperature = request.IgnitionTemperature ?? 1,
                    IgnitionTemperatureUnit = request.IgnitionTemperatureUnit ?? string.Empty
                }
            };
        }

        private static BulkThroughTransportDischargeToIpasDto MapToBulk(SendThroughTransportDischargeToIpasRequest request)
        {
            return new BulkThroughTransportDischargeToIpasDto
            {
                HsCode = request.HSCode,
                Description = request.CommodityName,
                Weight = (float)request.Weight,
                Volume = (float)request.Volume,
                IsDangerous = request.IsDangerous,
                DangerousNotNoticed = false,
                Remark = "TO DO",
                DangerousSpecification = new DangerousSpecificationThroughTransportDischargeToIpasDto
                {
                    DangerousCode = request.DangerousCode ?? string.Empty,
                    Classification = request.Classification ?? string.Empty,
                    IgnitionTemperature = request.IgnitionTemperature ?? 1,
                    IgnitionTemperatureUnit = request.IgnitionTemperatureUnit ?? string.Empty
                }
            };
        }

        private static ContainerThroughTransportDischargeToIpasDto MapToContainer(SendThroughTransportDischargeToIpasRequest request)
        {
            return new ContainerThroughTransportDischargeToIpasDto
            {
                ContainerNo = request.ContainerNo ?? string.Empty,
                ContainerTypeAndSizeCode = request.ContainerTypeAndCode ?? string.Empty,
                SealNumber = string.Empty,
                Remark = "TO DO",
                IsDangerous = request.IsDangerous,
                DangerousNotNoticed = false,
                DangerousSpecification = new DangerousSpecificationThroughTransportDischargeToIpasDto
                {
                    DangerousCode = request.DangerousCode ?? string.Empty,
                    Classification = request.Classification ?? string.Empty,
                    IgnitionTemperature = request.IgnitionTemperature ?? 1,
                    IgnitionTemperatureUnit = request.IgnitionTemperatureUnit ?? string.Empty
                },
                DischargeSpecification = new DischargeSpecificationThroughTransportDischargeToIpasDto
                {
                    IsBundled = false,
                    IsOG = false,
                    IsUsedSpecialEquipment = false,
                    SpecialEquipmentOwner = string.Empty,
                    CraneNo = string.Empty,
                    CraneDriver = string.Empty,
                    TallyMan = string.Empty,
                    HandlingTypeId = 1
                }
            };
        }

        public static List<SendThroughTransportDischargeToIpasDto> Map(List<SendThroughTransportDischargeToIpasRequest> requests)
        {
            return requests.Select(Map).ToList();
        }
    }
}
