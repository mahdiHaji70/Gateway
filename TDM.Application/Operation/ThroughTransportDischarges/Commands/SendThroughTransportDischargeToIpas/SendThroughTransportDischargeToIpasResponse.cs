namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas
{
    public class SendThroughTransportDischargeToIpasResponse
    {
        public Guid ThroughTransportDischargeId { get; set; }
        public Guid? IpasThroughTransportDischargeId { get; set; }
        public bool IsSent { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
