using TDM.Domain.Entities;

namespace TDM.Application.Doc.StoreReceipts.Commands.CreateStoreExitDocument
{
    public sealed class StoreExitDischargeCapacity
    {
        public StoreReceiptOperation DischargeOperation { get; init; } = default!;
        public long PreviouslyExitedPackNb { get; init; }
        public decimal PreviouslyExitedWeight { get; init; }
    }
}
