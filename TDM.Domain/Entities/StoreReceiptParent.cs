namespace TDM.Domain.Entities
{
    public class StoreReceiptParent
    {
        public Guid StoreReceiptHeadId { get; private set; }
        public StoreReceiptHead StoreReceiptHead { get; private set; } = null!;
        public Guid ParentStoreReceiptHeadId { get; private set; }
        public StoreReceiptHead ParentStoreReceiptHead { get; private set; } = null!;

        private StoreReceiptParent() { }

        internal StoreReceiptParent(StoreReceiptHead receipt, StoreReceiptHead parent)
        {
            StoreReceiptHead = receipt;
            StoreReceiptHeadId = receipt.Id;
            ParentStoreReceiptHead = parent;
            ParentStoreReceiptHeadId = parent.Id;
        }
    }
}
