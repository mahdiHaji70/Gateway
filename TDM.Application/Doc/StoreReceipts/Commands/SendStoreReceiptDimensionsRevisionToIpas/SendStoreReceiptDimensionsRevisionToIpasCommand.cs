using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptDimensionsRevisionToIpas
{
    public class SendStoreReceiptDimensionsRevisionToIpasCommand : IRequest<Guid>
    {
        public Guid StoreReceiptId { get; set; }
        public DateTime Date { get; set; }
        public string Remark { get; set; } = string.Empty;
    }
}
