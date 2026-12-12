namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptRevisionRequestDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string TerminalCode { get; set; } = null!;
        public string Remark { get; set; } = null!;
        public List<StoreReceiptRevisionContainerRequestDto> ContainerList { get; set; } = [];
        public List<StoreReceiptRevisionCargoRequestDto> GeneralCargoList { get; set; } = [];
        public List<StoreReceiptRevisionBulkRequestDto> BulkList { get; set; } = [];
    }
}
