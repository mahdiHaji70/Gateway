namespace ExternalIntegration.Service.Sync.DTOs
{
    public class StoreReceiptRevisionContainerDto
    {
        public string ContainerNo { get; set; } = null!;
        public List<StoreReceiptRevisionCargoDto> GoodList { get; set; } = [];
    }
}
