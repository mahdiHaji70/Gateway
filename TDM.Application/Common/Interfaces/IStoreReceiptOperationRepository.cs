using TDM.Domain.Entities;
using TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument;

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
