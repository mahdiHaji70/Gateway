using System.ComponentModel.DataAnnotations;

namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class StoreReceiptDimensionsRevisionDto
    {
        [Required]
        public string WarehouseReceiptNo { get; set; } = null!;
        [Required]
        public string TerminalCode { get; set; } = null!;
        public DateTime Date { get; set; }
        [Required]
        public string Remark { get; set; } = null!;
        public List<StoreReceiptDimensionsRevisionGoodDto> Goods { get; set; } = [];
    }
}
