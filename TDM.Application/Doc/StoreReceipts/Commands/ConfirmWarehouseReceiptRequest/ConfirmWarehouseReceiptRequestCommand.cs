using MediatR;
using System.ComponentModel.DataAnnotations;

namespace TDM.Application.Doc.StoreReceipts.Commands.ConfirmWarehouseReceiptRequest
{
    public class ConfirmWarehouseReceiptRequestCommand : IRequest<bool>
    {
        [Required]
        public string TerminalCode { get; set; } = null!;
        public Guid RequestId { get; set; }
        [Required]
        public bool? IsApproved { get; set; }
        public string? Description { get; set; }
    }
}
