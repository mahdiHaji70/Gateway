using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptRevisionToIpas
{
    public class SendStoreReceiptRevisionToIpasCommand : IRequest<Guid>
    {
        public Guid StoreReceiptId { get; set; }
        public DateTime Date { get; set; }
        public string Remark { get; set; } = string.Empty;
    }
}
