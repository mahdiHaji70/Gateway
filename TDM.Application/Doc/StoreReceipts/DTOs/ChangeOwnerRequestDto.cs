namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ChangeOwnerRequestDto
    {
        public Guid RequestId { get; set; }
        public string? Port { get; set; }
        public string? PortCode { get; set; }
        public string? Terminal { get; set; }
        public string? TerminalCode { get; set; }
        public DateTime Date { get; set; }
        public string? Remark { get; set; }
        public string? State { get; set; }
        public List<ChangeOwnerRequestOwnerDto> NewOwner { get; set; } = [];
        public List<ChangeOwnerRequestOwnerRepDto> NewOwnerRep { get; set; } = [];
        public string? RequestRemark { get; set; }
        public string? TaskRegisterDate { get; set; }
        public List<ChangeOwnerRequestReceiptDto> WarehouseReceipts { get; set; } = [];
    }
}
