using TDM.Domain.Entities;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument
{
    public sealed class StoreExitDischargeCapacity
    {
        public StoreReceiptOperation DischargeOperation { get; init; } = null!;
        public long PreviouslyExitedPackNb { get; init; }
        public decimal PreviouslyExitedWeight { get; init; }
    }
}
