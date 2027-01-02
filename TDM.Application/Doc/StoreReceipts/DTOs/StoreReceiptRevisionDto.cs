using System.ComponentModel.DataAnnotations;

namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class StoreReceiptRevisionDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        [Required]
        public string TerminalCode { get; set; } = null!;
        [Required]
        public string Remark { get; set; } = null!;
        public List<StoreReceiptRevisionContainerDto> ContainerList { get; set; } = [];
        public List<StoreReceiptRevisionCargoDto> GeneralCargoList { get; set; } = [];
        public List<StoreReceiptRevisionBulkDto> BulkList { get; set; } = [];
    }
}
