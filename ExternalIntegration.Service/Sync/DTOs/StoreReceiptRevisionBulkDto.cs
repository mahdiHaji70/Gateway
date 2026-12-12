namespace ExternalIntegration.Service.Sync.DTOs
{
    public class StoreReceiptRevisionBulkDto
    {
        public StoreReceiptRevisionBulkGoodDto Good { get; set; } = null!;
        public StoreReceiptRevisionBulkSourceDto Source { get; set; } = null!;
    }
}
