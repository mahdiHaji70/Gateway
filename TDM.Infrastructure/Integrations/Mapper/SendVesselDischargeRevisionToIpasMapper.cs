using System;
using System.Collections.Generic;
using System.Linq;
using TDM.Application.Operation.VesselDischarges.Commands.SendVesselDischargeRevisionToIpas;
using TDM.Domain.Enums;
using TDM.Infrastructure.Integrations.Requests;

namespace TDM.Infrastructure.Integrations.Mapper
{
    public static class SendVesselDischargeRevisionToIpasMapper
    {
        public static SendVesselDischargeRevisionToIpasDto Map(SendVesselDischargeRevisionToIpasRequest sendVesselDischargeToIpasRequest)
        {
            return new SendVesselDischargeRevisionToIpasDto
            {
                Id = sendVesselDischargeToIpasRequest.IpasVesselDischargeId.GetValueOrDefault(),
                Date = sendVesselDischargeToIpasRequest.RevisionDate,
                VoyageNoticeNo = sendVesselDischargeToIpasRequest.ManifestNoticeNo,
                TerminalCode = sendVesselDischargeToIpasRequest.TerminalCode,
                BillOfLadingId = sendVesselDischargeToIpasRequest.IpasItemId,
                TallyMan = "TO DO",
                CarrierIdNumber = "TO DO",
                CarrierType = 1,
                CarrierEmptyWeight = 1000m,
                CarrierFullWeight = sendVesselDischargeToIpasRequest.Weight + 1000m,
                GateInDateTime = sendVesselDischargeToIpasRequest.DischargeDate,
                GateOutDateTime = sendVesselDischargeToIpasRequest.DischargeDate,
                IsFullyDischargedNoticed = sendVesselDischargeToIpasRequest.IsDischargeCompleted,
                Remark = "TO DO",

                GeneralCargoList = sendVesselDischargeToIpasRequest.CargoTypeId == CargoTypes.GeneralCargo
                    ? new List<SendGeneralCargoVesselDischargeRevisionToIpasDto> { MapToGeneralCargo(sendVesselDischargeToIpasRequest) }
                    : new List<SendGeneralCargoVesselDischargeRevisionToIpasDto>(),

                BulkList = sendVesselDischargeToIpasRequest.CargoTypeId == CargoTypes.Bulk
                    ? new List<SendBulkVesselDischargeRevisionToIpasDto> { MapToBulk(sendVesselDischargeToIpasRequest) }
                    : new List<SendBulkVesselDischargeRevisionToIpasDto>(),

                ContainerList = sendVesselDischargeToIpasRequest.CargoTypeId == CargoTypes.Container
                    ? new List<SendContainerVesselDischargeRevisionToIpasDto> { MapToContainer(sendVesselDischargeToIpasRequest) }
                    : new List<SendContainerVesselDischargeRevisionToIpasDto>()
            };
        }

        private static SendGeneralCargoVesselDischargeRevisionToIpasDto MapToGeneralCargo(SendVesselDischargeRevisionToIpasRequest request)
        {
            return new SendGeneralCargoVesselDischargeRevisionToIpasDto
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
                DangerousSpecification = new SendDangerousSpecificationVesselDischargeRevisionToIpasDto
                {
                    DangerousCode = request.DangerousCode ?? string.Empty,
                    Classification = request.Classification ?? string.Empty,
                    IgnitionTemperature = request.IgnitionTemperature,
                    IgnitionTemperatureUnit = request.IgnitionTemperatureUnit ?? string.Empty
                }
            };
        }

        private static SendBulkVesselDischargeRevisionToIpasDto MapToBulk(SendVesselDischargeRevisionToIpasRequest request)
        {
            return new SendBulkVesselDischargeRevisionToIpasDto
            {
                HsCode = request.HSCode,
                Description = request.CommodityName,
                Weight = request.Weight,
                Volume = request.Volume,
                IsDangerous = request.IsDangerous,
                DangerousNotNoticed = false,
                Remark = "TO DO",
                DangerousSpecification = new SendDangerousSpecificationVesselDischargeRevisionToIpasDto
                {
                    DangerousCode = request.DangerousCode ?? string.Empty,
                    Classification = request.Classification ?? string.Empty,
                    IgnitionTemperature = request.IgnitionTemperature,
                    IgnitionTemperatureUnit = request.IgnitionTemperatureUnit ?? string.Empty
                }
            };
        }

        private static SendContainerVesselDischargeRevisionToIpasDto MapToContainer(SendVesselDischargeRevisionToIpasRequest request)
        {
            return new SendContainerVesselDischargeRevisionToIpasDto
            {
                ContainerNo = request.ContainerNo ?? string.Empty,
                ContainerTypeAndSizeCode = request.ContainerTypeAndCode ?? string.Empty,
                SealNumber = request.SealNumber ?? string.Empty,
                Remark = "TO DO",
                IsDangerous = request.IsDangerous,
                DangerousNotNoticed = false,
                DangerousSpecification = new SendDangerousSpecificationVesselDischargeRevisionToIpasDto
                {
                    DangerousCode = request.DangerousCode ?? string.Empty,
                    Classification = request.Classification ?? string.Empty,
                    IgnitionTemperature = request.IgnitionTemperature,
                    IgnitionTemperatureUnit = request.IgnitionTemperatureUnit ?? string.Empty
                },
                DischargeSpecification = new SendVesselDischargeSpecificationRevisionToIpasDto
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

        public static List<SendVesselDischargeRevisionToIpasDto> Map(List<SendVesselDischargeRevisionToIpasRequest> requests)
        {
            return requests.Select(Map).ToList();
        }
    }
}
