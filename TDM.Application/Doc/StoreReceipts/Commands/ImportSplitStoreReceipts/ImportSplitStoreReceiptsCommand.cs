using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportSplitStoreReceipts
{
    public class ImportSplitStoreReceiptsCommand : IRequest<List<Guid>>
    {
        public Guid RequestId { get; set; }
        public string TerminalCode { get; set; } = null!;
    }
}
