using MediatR;

namespace TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptRevision
{
    public class RegisterStoreReceiptRevisionCommand : IRequest<Guid>
    {
        public Guid ParentStoreReceiptId { get; set; }
        public List<StoreReceiptOperationRevision> Operations { get; set; } = [];
    }

    public class StoreReceiptOperationRevision
    {
        public Guid StoreReceiptOperationId { get; set; }
        public Guid? StoreReceiptContainerGoodId { get; set; }
        public Guid PackageId { get; set; }
        public Guid StoreId { get; set; }
        public long PackNb { get; set; }
        public decimal Weight { get; set; }
    }
}
