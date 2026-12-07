using TDM.Domain.Entities;
using TDM.Application.Doc.StoreReceipts.Commands.CreateStoreExitDocument;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreReceiptOperationRepository : IRepository<StoreReceiptOperation>
    {
        Task<IReadOnlyList<StoreExitDischargeCapacity>> GetDischargeOperationsForExitAsync(
            Guid storeReceiptId,
            string terminalCode,
            CancellationToken cancellationToken = default);
    }
}
