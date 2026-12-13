using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas
{
    public static class SendThroughTransportDischargeToIpasRequestMapper
    {
        public static SendThroughTransportDischargeToIpasRequest Map(ThroughTransportDischarge source)
        {
            ArgumentNullException.ThrowIfNull(source);

            var isContainer = source.ThroughTransport?.CargoTypeId == CargoTypes.Container;
            var good = isContainer ? null : source.ThroughTransportGood;

            return new SendThroughTransportDischargeToIpasRequest
            {
                Id = source.Id,
                TerminalCode = source.TerminalCode,
                VoyageNoticeNo = source.ThroughTransport?.Voyage?.NoticeNo ?? string.Empty,
                BillOfLadingId = (isContainer ? source.ThroughTransportContainer?.BillOfLadingId : good?.BillOfLadingId) ?? Guid.Empty,
                CargoTypeId = source.ThroughTransport?.CargoTypeId ?? Guid.Empty,
                DischargeDate = source.DischargeDate,
                PackNB = source.PackNB,
                Weight = source.Weight,
                Volume = source.Volume,
                UnitWeight = source.UnitWeight,
                Width = source.Width,
                Height = source.Height,
                Length = source.Length,
                HSCode = good?.Commodity?.HsCode ?? string.Empty,
                CommodityName = good?.Description ?? string.Empty,
                PackageCode = good?.Package?.Code ?? string.Empty,
                ContainerNo = source.ThroughTransportContainer?.Container?.No,
                ContainerTypeAndCode = source.ThroughTransportContainer?.Container?.ContainerTypeAndSize?.TypeAndSizeCode,
                IsNonPalletized = source.IsNonPalletized,
                IsDamaged = source.IsDamaged,
                IsVoluminous = source.IsVoluminous,
                IsDangerous = source.IsDangerous,
                DangerousCode = source.DangerousCode,
                Classification = source.Classification,
                IgnitionTemperature = source.IgnitionTemperature,
                IgnitionTemperatureUnit = source.IgnitionTemperatureUnit
            };
        }

        public static List<SendThroughTransportDischargeToIpasRequest> Map(List<ThroughTransportDischarge> discharges)
        {
            return discharges.Select(Map).ToList();
        }
    }
}
