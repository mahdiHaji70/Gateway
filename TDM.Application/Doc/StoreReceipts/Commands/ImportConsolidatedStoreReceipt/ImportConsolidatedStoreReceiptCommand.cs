using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportConsolidatedStoreReceipt
{
    public class ImportConsolidatedStoreReceiptCommand : IRequest<Guid>
    {
        public Guid RequestId { get; set; }
        public string TerminalCode { get; set; } = null!;
    }
}
