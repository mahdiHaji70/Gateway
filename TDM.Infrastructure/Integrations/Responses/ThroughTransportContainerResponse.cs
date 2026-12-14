namespace TDM.Infrastructure.Integrations.Responses
{
    public class ThroughTransportContainerResponse
    {
        public string ContainerNo { get; set; } = string.Empty;
        public string ContainerTypeAndSize { get; set; } = string.Empty;
        public string ContainerTypeAndSizeCode { get; set; } = string.Empty;
        public List<ThroughTransportGoodResponse> Goods { get; set; } = [];
    }
}
