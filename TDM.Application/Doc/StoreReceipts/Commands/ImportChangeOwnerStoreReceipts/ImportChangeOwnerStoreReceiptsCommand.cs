using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportChangeOwnerStoreReceipts
{
    public class ImportChangeOwnerStoreReceiptsCommand : IRequest<List<Guid>>
    {
        public Guid RequestId { get; set; }
        public string TerminalCode { get; set; } = null!;
    }
}
