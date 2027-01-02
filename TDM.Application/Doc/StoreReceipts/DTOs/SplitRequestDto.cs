namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class SplitRequestDto
    {
        public Guid RequestId { get; set; }
        public string? Port { get; set; }
        public string? PortCode { get; set; }
        public string? Terminal { get; set; }
        public string? TerminalCode { get; set; }
        public DateTime Date { get; set; }
        public string? Remark { get; set; }
        public string? State { get; set; }
        public SplitRequestOwnerDto? Owner { get; set; }
        public SplitRequestOwnerRepDto? OwnerRep { get; set; }
        public string? RequestRemark { get; set; }
        public DateTime? TaskRegisterDate { get; set; }
        public string? WarehouseReceiptNo { get; set; }
        public List<SplitRequestItemDto> Items { get; set; } = [];
    }
}
