namespace ExternalIntegration.Service.Sync.DTOs
{
    public class SplitRequestItemDto
    {
        public List<SplitRequestGeneralCargoDto> GeneralCargoList { get; set; } = [];
        public List<SplitRequestBulkDto> BulkList { get; set; } = [];
        public List<SplitRequestContainerDto> ContainerList { get; set; } = [];
    }
}
