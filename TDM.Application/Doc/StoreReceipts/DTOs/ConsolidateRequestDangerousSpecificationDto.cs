namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ConsolidateRequestDangerousSpecificationDto
    {
        public string DangerousCode { get; set; }
        public string Classification { get; set; }
        public decimal? IgnitionTemperature { get; set; }
        public string IgnitionTemperatureUnit { get; set; }
    }
}
