using System;

namespace TDM.Application.Operation.ThroughTransportDischarges.DTOs
{
    public class GroupedThroughTransportDischargeDto
    {
        public string TerminalCode { get; set; } = string.Empty;

        public Guid ThroughTransportId { get; set; }
        public Guid? StoreId { get; set; }
        public string? StoreName { get; set; }
        public Guid? ThroughTransportGoodId { get; set; }
        public string ThroughTransportNo { get; set; } = string.Empty;
        public Guid? ThroughTransportContainerId { get; set; }
        public string? ContainerNo { get; set; }
        public DateTime DischargeDate { get; set; }
        public long PackNB { get; set; }
        public decimal Weight { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Length { get; set; }
        public decimal Volume { get; set; }
        public bool IsNonPalletized { get; set; }
        public bool IsDamaged { get; set; }
        public bool IsVoluminous { get; set; }
        public bool IsDangerous { get; set; }
        public string? DangerousCode { get; set; }
        public string? Classification { get; set; }
        public decimal? IgnitionTemperature { get; set; }
        public string? IgnitionTemperatureUnit { get; set; }
        public Guid? IpasThroughTransportDischargeId { get; set; }
        public DateTime? IpasThroughTransportDischargeReceivedAt { get; set; }
        public decimal UnitWeight { get; set; }
        public bool IsSend { get; set; }
    }
}
