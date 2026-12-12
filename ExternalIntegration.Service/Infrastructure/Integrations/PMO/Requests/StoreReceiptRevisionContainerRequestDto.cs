namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptRevisionContainerRequestDto
    {
        public string ContainerNo { get; set; } = null!;
        public List<StoreReceiptRevisionCargoRequestDto> GoodList { get; set; } = [];
    }
}
