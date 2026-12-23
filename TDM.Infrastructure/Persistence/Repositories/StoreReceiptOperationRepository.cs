using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class StoreReceiptOperationRepository : Repository<StoreReceiptOperation>, IStoreReceiptOperationRepository
    {
        public StoreReceiptOperationRepository(TDMDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<StoreExitDischargeCapacity>> GetDischargeOperationsForExitAsync(
            Guid storeReceiptId,
            string terminalCode,
            CancellationToken cancellationToken = default)
        {
            var operationTypeCode = OperationTypeCode.PRT.ToString();
            var serviceCode = ServiceCode.DIS.ToString();

            var dischargeOperations = await _dbSet
                .AsNoTracking()
                .Include(x => x.StoreReceiptHead)
                .Include(x => x.Store)
                .Include(x => x.StoreReceiptContainer)
                    .ThenInclude(x => x!.Container)
                .Include(x => x.StoreReceiptGood)
                    .ThenInclude(x => x!.Commodity)
                .Where(x => x.StoreReceiptHeadId == storeReceiptId
                    && x.StoreReceiptHead.TerminalCode == terminalCode
                    && x.OperationType.Code == operationTypeCode
                    && x.Service.Code == serviceCode)
                .OrderBy(x => x.Date)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            if (dischargeOperations.Count == 0)
                return Array.Empty<StoreExitDischargeCapacity>();

            var dischargeOperationIds = dischargeOperations
                .Select(x => x.Id)
                .ToArray();

            var exitOperationTypeCode = OperationTypeCode.EFS.ToString();
            var exitServiceCode = ServiceCode.STRG.ToString();
            var validatedStateCode = StoreExitDocumentStateCode.Validated.ToString();

            var previousExitRows = await _dbSet
                .AsNoTracking()
                .Where(x => x.ParentId.HasValue
                    && dischargeOperationIds.Contains(x.ParentId.Value)
                    && x.OperationType.Code == exitOperationTypeCode
                    && x.Service.Code == exitServiceCode
                    && x.StoreExitDocument != null
                    && x.StoreExitDocument.StoreExitDocumentState.Code == validatedStateCode)
                .Select(x => new
                {
                    ParentId = x.ParentId!.Value,
                    x.PackNb,
                    x.Weight
                })
                .ToListAsync(cancellationToken);

            var previousExitsByParent = previousExitRows
                .GroupBy(x => x.ParentId)
                .ToDictionary(
                    group => group.Key,
                    group => new
                    {
                        PackNb = group.Sum(x => x.PackNb),
                        Weight = group.Sum(x => x.Weight)
                    });

            return dischargeOperations
                .Select(discharge =>
                {
                    previousExitsByParent.TryGetValue(discharge.Id, out var previousExit);
                    return new StoreExitDischargeCapacity
                    {
                        DischargeOperation = discharge,
                        PreviouslyExitedPackNb = previousExit?.PackNb ?? 0,
                        PreviouslyExitedWeight = previousExit?.Weight ?? 0
                    };
                })
                .ToList();
        }

        public async override Task<PagedResult<StoreReceiptOperation>?> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(x => x.StoreReceiptHead)
                .Include(x => x.StoreReceiptContainer)
                .Include(x => x.OperationType)
                .Include(x => x.Service)
                .Include(x => x.Store);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<StoreReceiptOperation>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async override Task<StoreReceiptOperation?> GetAsync(Guid id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.StoreReceiptHead)
                .Include(x => x.StoreReceiptContainer)
                .Include(x => x.OperationType)
                .Include(x => x.Service)
                .Include(x => x.Store)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
