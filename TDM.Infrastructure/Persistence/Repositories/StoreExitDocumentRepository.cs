using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class StoreExitDocumentRepository : Repository<StoreExitDocument>, IStoreExitDocumentRepository
    {
        public StoreExitDocumentRepository(TDMDbContext context) : base(context) { }

        public async Task<PagedResult<StoreExitDocument>> GetPagedForTerminalAsync(
            int pageNumber,
            int pageSize,
            string terminalCode,
            string? search,
            DateTime? dateFrom,
            DateTime? dateTo,
            Guid? storeReceiptId,
            Guid? stateId,
            CancellationToken cancellationToken = default)
        {
            IQueryable<StoreExitDocument> query = _dbSet
                .AsNoTracking()
                .Where(x => x.StoreReceiptHead.TerminalCode == terminalCode);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.Serial.Contains(term)
                    || x.VehicleNumber.Contains(term)
                    || x.StoreReceiptHead.IPASStoreReceiptNo.Contains(term)
                    || x.StoreReceiptHead.VoyageNoticeNo.Contains(term)
                    || (x.StoreReceiptHead.Declaration != null
                        && x.StoreReceiptHead.Declaration.IpasDeclarationNo != null
                        && x.StoreReceiptHead.Declaration.IpasDeclarationNo.Contains(term))
                    || (x.StoreReceiptHead.ManifestItem != null
                        && x.StoreReceiptHead.ManifestItem.ManifestNo.Contains(term)));
            }

            if (dateFrom.HasValue)
                query = query.Where(x => x.IssueDate >= dateFrom.Value.Date);
            if (dateTo.HasValue)
            {
                var dateToExclusive = dateTo.Value.Date.AddDays(1);
                query = query.Where(x => x.IssueDate < dateToExclusive);
            }
            if (storeReceiptId.HasValue)
                query = query.Where(x => x.StoreReceiptHeadId == storeReceiptId.Value);
            if (stateId.HasValue)
                query = query.Where(x => x.StoreExitDocumentStateId == stateId.Value);

            query = query
                .Include(x => x.StoreExitDocumentState)
                .Include(x => x.StoreReceiptHead).ThenInclude(x => x!.ArrivalType)
                .Include(x => x.StoreReceiptHead).ThenInclude(x => x!.CargoType)
                .Include(x => x.StoreReceiptOperations);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(x => x.IssueDate)
                .ThenByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<StoreExitDocument>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public Task<StoreExitDocument?> GetByIdForTerminalAsync(
            Guid id,
            string terminalCode,
            CancellationToken cancellationToken = default)
        {
            return _dbSet
                .AsNoTracking()
                .Include(x => x.StoreExitDocumentState)
                .Include(x => x.StoreReceiptHead).ThenInclude(x => x!.ArrivalType)
                .Include(x => x.StoreReceiptHead).ThenInclude(x => x!.CargoType)
                .Include(x => x.StoreReceiptOperations)
                .FirstOrDefaultAsync(
                    x => x.Id == id && x.StoreReceiptHead.TerminalCode == terminalCode,
                    cancellationToken);
        }

        public Task<StoreExitDocument?> GetForValidationAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.StoreExitDocumentState)
                .Include(x => x.StoreReceiptHead)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<StoreExitDocument?> GetForVesselLoadingAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.Voyage)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptHead).ThenInclude(x => x.Declaration)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptContainer).ThenInclude(x => x!.Container)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.Store)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Commodity)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Package)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<StoreExitDocument?> GetForSeaDeliveryAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptHead).ThenInclude(x => x.ManifestItem)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptContainer).ThenInclude(x => x!.Container)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.Store)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Commodity)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Package)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<StoreExitDocument?> GetForThroughTransportDeliveryAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptContainer).ThenInclude(x => x!.Container)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptHead).ThenInclude(x => x.ThroughTransport).ThenInclude(x => x!.Voyage)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptHead).ThenInclude(x => x.ThroughTransport).ThenInclude(x => x!.ThroughTransportGoods)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptHead).ThenInclude(x => x.ThroughTransport).ThenInclude(x => x!.ThroughTransportContainers)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Commodity)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Package)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<StoreExitDocument?> GetForLandDeliveryAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.StoreExitDocumentState)
                .Include(x => x.StoreReceiptHead).ThenInclude(x => x!.Declaration)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptHead).ThenInclude(x => x.Declaration)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptContainer).ThenInclude(x => x!.Container)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.Store)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Commodity)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreReceiptGood).ThenInclude(x => x!.Package)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<Guid?> GetStateIdByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return _context.Set<StoreExitDocumentState>()
                .AsNoTracking()
                .Where(x => x.Code == code)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
