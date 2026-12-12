namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptRevisionBulkSourceRequestDto
    {
        public string HsCode { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsDangerous { get; set; }
        public bool? DangerousNotNoticed { get; set; }
    }
}
