using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptDimensionsRevision
{
    public class RegisterStoreReceiptDimensionsRevisionCommand : IRequest<Guid>
    {
        public Guid ParentStoreReceiptId { get; set; }
        public List<StoreReceiptOperationDimensionsRevision> Operations { get; set; } = [];
    }

    public class StoreReceiptOperationDimensionsRevision
    {
        public Guid StoreReceiptOperationId { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Length { get; set; }
    }
}
