using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;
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

        public async Task<StoreExitDocumentDto?> GetByIdForTerminalAsync(
            Guid id,
            string terminalCode,
            CancellationToken cancellationToken = default)
        {
            var documentQuery = _dbSet
                .AsNoTracking()
                .Where(x => x.Id == id && x.StoreReceiptHead.TerminalCode == terminalCode);

            var receiptIds = documentQuery.Select(document => document.StoreReceiptHeadId);
            var storeNamesByReceipt = _context.Set<StoreReceiptOperation>()
                .AsNoTracking()
                .Where(operation => receiptIds.Contains(operation.StoreReceiptHeadId))
                .Select(operation => new
                {
                    operation.StoreReceiptHeadId,
                    StoreName = operation.Store.Name
                })
                .Distinct()
                .GroupBy(operation => operation.StoreReceiptHeadId)
                .Select(group => new
                {
                    StoreReceiptHeadId = group.Key,
                    StoreNames = string.Join(", ", group.Select(operation => operation.StoreName))
                });

            return await (
                from document in documentQuery
                join storeGroup in storeNamesByReceipt
                    on document.StoreReceiptHeadId equals storeGroup.StoreReceiptHeadId into receiptStores
                from storeNames in receiptStores.DefaultIfEmpty()
                select new StoreExitDocumentDto
                {
                    Id = document.Id,
                    Serial = document.Serial,
                    VehicleNumber = document.VehicleNumber,
                    IssueDate = document.IssueDate,
                    LoadingPermitId = document.LoadingPermitId,
                    StoreReceiptId = document.StoreReceiptHeadId,
                    IpasStoreReceiptNo = document.StoreReceiptHead.IPASStoreReceiptNo,
                    StoreNames = storeNames == null ? null : storeNames.StoreNames,
                    ArrivalTypeCode = document.StoreReceiptHead.ArrivalType.Code,
                    ArrivalTypeName = document.StoreReceiptHead.ArrivalType.Name,
                    CargoTypeId = document.StoreReceiptHead.CargoTypeId,
                    CargoTypeName = document.StoreReceiptHead.CargoType.Name,
                    StateCode = document.StoreExitDocumentState.Code,
                    StateName = document.StoreExitDocumentState.Name,
                    PackNb = document.StoreReceiptOperations.Sum(operation => operation.PackNb),
                    Weight = document.StoreReceiptOperations.Sum(operation => operation.Weight),
                    IpasDeliveryId = document.IpasDeliveryId,
                    IpasDeliverySerialNo = document.IpasDeliverySerialNo
                })
                .FirstOrDefaultAsync(cancellationToken);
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
