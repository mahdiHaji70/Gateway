namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class SplitRequestContainerDto
    {
        public string? ContainerNo { get; set; }
        public string? ContainerTypeAndSizeCode { get; set; }
        public string? SealNumber { get; set; }
        public string? Remark { get; set; }
        public SplitRequestContainerGoodDto? Good { get; set; }
    }
}
