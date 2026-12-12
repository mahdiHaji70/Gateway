using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class StoreExitDocumentStateRepository
        : Repository<StoreExitDocumentState>, IStoreExitDocumentStateRepository
    {
        public StoreExitDocumentStateRepository(TDMDbContext context) : base(context)
        {
        }

        public async Task<PagedResult<StoreExitDocumentState>?> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            CancellationToken cancellationToken = default)
        {
            var query = _dbSet.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.Trim();
                query = query.Where(x => x.Name.Contains(searchTerm) || x.Code.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<StoreExitDocumentState>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public Task<StoreExitDocumentState?> GetByCodeAsync(
            string code,
            CancellationToken cancellationToken = default)
        {
            return _dbSet.FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
        }

        public Task<bool> CodeExistsAsync(
            string code,
            Guid? exceptId = null,
            CancellationToken cancellationToken = default)
        {
            return _dbSet.AnyAsync(
                x => x.Code == code && (!exceptId.HasValue || x.Id != exceptId.Value),
                cancellationToken);
        }

        public Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _context.StoreExitDocuments
                .AnyAsync(x => x.StoreExitDocumentStateId == id, cancellationToken);
        }
    }
}
