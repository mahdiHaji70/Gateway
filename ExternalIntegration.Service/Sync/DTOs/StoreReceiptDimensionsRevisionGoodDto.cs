namespace ExternalIntegration.Service.Sync.DTOs
{
    public class StoreReceiptDimensionsRevisionGoodDto
    {
        public StoreReceiptDimensionsRevisionSourceGoodDto SourceGood { get; set; } = null!;
        public List<StoreReceiptDimensionsRevisionDestinationDto> Destinations { get; set; } = [];
    }
}
