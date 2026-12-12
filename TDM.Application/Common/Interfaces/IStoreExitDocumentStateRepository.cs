using TDM.Application.Common.Models;
using TDM.Domain.Entities;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreExitDocumentStateRepository : IRepository<StoreExitDocumentState>
    {
        Task<PagedResult<StoreExitDocumentState>?> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            CancellationToken cancellationToken = default);
        Task<StoreExitDocumentState?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(string code, Guid? exceptId = null, CancellationToken cancellationToken = default);
        Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
