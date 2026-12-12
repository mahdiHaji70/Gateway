namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptDimensionsRevisionGoodRequestDto
    {
        public StoreReceiptDimensionsRevisionSourceGoodRequestDto SourceGood { get; set; } = null!;
        public List<StoreReceiptDimensionsRevisionDestinationRequestDto> Destinations { get; set; } = [];
    }
}
