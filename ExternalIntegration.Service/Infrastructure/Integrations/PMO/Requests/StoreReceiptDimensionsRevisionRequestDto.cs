namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class StoreReceiptDimensionsRevisionRequestDto
    {
        public string WarehouseReceiptNo { get; set; } = null!;
        public string TerminalCode { get; set; } = null!;
        public DateTime Date { get; set; }
        public string Remark { get; set; } = null!;
        public List<StoreReceiptDimensionsRevisionGoodRequestDto> Goods { get; set; } = [];
    }
}
