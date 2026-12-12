namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptRevisionCargoRequestDto
    {
        public StoreReceiptRevisionGoodRequestDto Good { get; set; } = null!;
        public StoreReceiptRevisionSourceRequestDto Source { get; set; } = null!;
    }
}
