namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ChangeOwnerRequestContainerDto
    {
        public string? ContainerNo { get; set; }
        public string? ContainerTypeAndSizeCode { get; set; }
        public string? SealNumber { get; set; }
        public string? Remark { get; set; }
        public List<ChangeOwnerRequestContainerGoodDto> Good { get; set; } = [];
        public ChangeOwnerRequestDangerousSpecificationDto? DangerousSpecification { get; set; }
    }
}
