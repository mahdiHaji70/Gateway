namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ConsolidateRequestContainerGoodDto
    {
        public string? HSCode { get; set; }
        public string? Description { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal PackageQuantity { get; set; }
        public string? PackageTypeCode { get; set; }
        public string? PackageType { get; set; }
        public bool? DangerousNotNoticed { get; set; }
    }
}
