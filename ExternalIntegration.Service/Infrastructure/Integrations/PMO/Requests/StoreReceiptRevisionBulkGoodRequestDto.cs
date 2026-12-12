namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptRevisionBulkGoodRequestDto
    {
        public string HsCode { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Weight { get; set; }
        public decimal? Volume { get; set; }
        public bool IsDangerous { get; set; }
        public bool? DangerousNotNoticed { get; set; }
        public string Remark { get; set; } = null!;
        public StoreReceiptRevisionDangerousSpecificationRequestDto? DangerousSpecification { get; set; }
    }
}
