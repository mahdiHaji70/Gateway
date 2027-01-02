namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class WarehouseReceiptRequestConfirmationDto
    {
        public string TerminalCode { get; set; } = null!;
        public Guid RequestId { get; set; }
        public bool? IsApproved { get; set; }
        public string? Description { get; set; }
    }
}
