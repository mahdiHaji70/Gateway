namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class SplitRequestContainerGoodDto
    {
        public string? HSCode { get; set; }
        public string? Description { get; set; }
        public decimal Weight { get; set; }
        public string? PackageTypeCode { get; set; }
        public decimal PackageQuantity { get; set; }
        public SplitRequestDangerousSpecificationDto? DangerousSpecification { get; set; }
    }
}
