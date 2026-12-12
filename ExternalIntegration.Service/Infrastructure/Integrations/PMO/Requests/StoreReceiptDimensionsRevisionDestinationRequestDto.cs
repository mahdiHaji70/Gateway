namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptDimensionsRevisionDestinationRequestDto
    {
        public decimal PackageQuantity { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
    }
}
