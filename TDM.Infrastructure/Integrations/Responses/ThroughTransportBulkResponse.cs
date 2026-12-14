namespace TDM.Infrastructure.Integrations.Responses
{
    public class ThroughTransportBulkResponse
    {
        public string HsCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
    }
}
