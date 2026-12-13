namespace TDM.Application.Operation.ThroughTransportDischarges.DTOs
{
    public class SendThroughTransportDischargeResultDto
    {
        public Guid ThroughTransportDischargeId { get; set; }
        public Guid? IpasThroughTransportDischargeId { get; set; }
        public bool IsSent { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
