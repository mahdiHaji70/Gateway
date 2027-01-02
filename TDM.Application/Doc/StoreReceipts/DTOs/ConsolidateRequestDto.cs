namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ConsolidateRequestDto
    {
        public Guid RequestId { get; set; }
        public string? Port { get; set; }
        public string? PortCode { get; set; }
        public string? Terminal { get; set; }
        public string? TerminalCode { get; set; }
        public DateTime Date { get; set; }
        public string? Remark { get; set; }
        public string? State { get; set; }
        public List<ConsolidateRequestOwnerDto> Owner { get; set; } = [];
        public List<ConsolidateRequestOwnerRepDto> OwnerRep { get; set; } = [];
        public string? RequestRemark { get; set; }
        public DateTime? TaskRegisterDate { get; set; }
        public List<ConsolidateRequestReceiptDto> SourceWarehouseReceipts { get; set; } = [];
        public List<ConsolidateRequestReceiptDto> DestinationWarehouseReceipts { get; set; } = [];
    }
}
