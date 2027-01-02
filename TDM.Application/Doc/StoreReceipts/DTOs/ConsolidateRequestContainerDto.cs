namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ConsolidateRequestContainerDto
    {
        public string? ContainerNo { get; set; }
        public string? ContainerTypeAndSizeCode { get; set; }
        public string? SealNumber { get; set; }
        public string? Remark { get; set; }
        public List<ConsolidateRequestContainerGoodDto> Good { get; set; } = [];
        public ConsolidateRequestDangerousSpecificationDto? DangerousSpecification { get; set; }
    }
}
