namespace ExternalIntegration.Service.Sync.DTOs
{
    public class StoreReceiptRevisionBulkSourceDto
    {
        public string HsCode { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsDangerous { get; set; }
        public bool? DangerousNotNoticed { get; set; }
    }
}
