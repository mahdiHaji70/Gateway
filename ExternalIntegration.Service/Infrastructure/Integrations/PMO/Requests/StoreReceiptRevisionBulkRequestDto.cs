namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptRevisionBulkRequestDto
    {
        public StoreReceiptRevisionBulkGoodRequestDto Good { get; set; } = null!;
        public StoreReceiptRevisionBulkSourceRequestDto Source { get; set; } = null!;
    }
}
