namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class StoreReceiptRevisionCargoDto
    {
        public StoreReceiptRevisionGoodDto Good { get; set; } = null!;
        public StoreReceiptRevisionSourceDto Source { get; set; } = null!;
    }
}
