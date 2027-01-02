using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class StoreReceiptHeadRepository : Repository<StoreReceiptHead>, IStoreReceiptHeadRepository
    {
        public StoreReceiptHeadRepository(TDMDbContext context) : base(context)
        {

        }

        public Task<List<StoreReceiptHead>> GetForChangeOwnerAsync(
            string terminalCode, IEnumerable<string> receiptNos, CancellationToken cancellationToken = default)
        {
            var numbers = receiptNos.ToList();
            return _dbSet
                .Include(x => x.StoreReceiptGoods)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreExitDocument)
                .Where(x => x.TerminalCode == terminalCode && numbers.Contains(x.IPASStoreReceiptNo)
                    && x.StoreReceiptStatusId == TDM.Domain.Enums.StoreReceiptStatuses.Active)
                .OrderBy(x => x.IPASStoreReceiptNo)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
        }

        public Task<List<StoreReceiptHead>> GetForConsolidationAsync(
            string terminalCode, IEnumerable<string> receiptNos, CancellationToken cancellationToken = default)
        {
            var numbers = receiptNos.ToList();
            return _dbSet
                .Include(x => x.StoreReceiptGoods)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreExitDocument)
                .Where(x => x.TerminalCode == terminalCode && numbers.Contains(x.IPASStoreReceiptNo)
                    && x.StoreReceiptStatusId == TDM.Domain.Enums.StoreReceiptStatuses.Active)
                .OrderBy(x => x.IPASStoreReceiptNo)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
        }

        public Task<StoreReceiptHead?> GetForSplitAsync(
            string terminalCode, string receiptNo, CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.StoreReceiptGoods).ThenInclude(x => x.Commodity)
                .Include(x => x.StoreReceiptGoods).ThenInclude(x => x.Package)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.Container)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods).ThenInclude(x => x.Commodity)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods).ThenInclude(x => x.Package)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.Service)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreExitDocument)
                .Where(x => x.TerminalCode == terminalCode && x.IPASStoreReceiptNo == receiptNo
                    && x.StoreReceiptStatusId == TDM.Domain.Enums.StoreReceiptStatuses.Active)
                .AsSplitQuery()
                .SingleOrDefaultAsync(cancellationToken);
        }

        public Task<bool> ExistsByRequestIdAsync(Guid requestId, string terminalCode, CancellationToken cancellationToken = default)
        {
            return _dbSet.AnyAsync(x => x.RequestId == requestId && x.TerminalCode == terminalCode, cancellationToken);
        }

        public Task<StoreReceiptHead?> GetForRevisionSubmissionAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbSet.AsTracking()
                .Include(x => x.Parents)
                .Include(x => x.StoreReceiptGoods).ThenInclude(x => x.Commodity)
                .Include(x => x.StoreReceiptGoods).ThenInclude(x => x.Package)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.Container)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods).ThenInclude(x => x.Commodity)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods).ThenInclude(x => x.Package)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.Service)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<StoreReceiptHead?> GetForRevisionAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbSet
                .Include(x => x.StoreReceiptGoods)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.Service)
                .Include(x => x.StoreReceiptOperations).ThenInclude(x => x.StoreExitDocument)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<List<StoreReceiptHead>> GetParentsAsync(
            string terminalCode, IEnumerable<string> receiptNos,
            CancellationToken cancellationToken = default)
        {
            var numbers = receiptNos.ToList();
            return _dbSet.Where(x => x.TerminalCode == terminalCode
                && x.StoreReceiptStatusId == TDM.Domain.Enums.StoreReceiptStatuses.Active
                && numbers.Contains(x.IPASStoreReceiptNo))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByIpasStoreReceiptNoAsync(
            string ipasStoreReceiptNo,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(
                x => x.IPASStoreReceiptNo == ipasStoreReceiptNo,
                cancellationToken);
        }


        public async override Task<PagedResult<StoreReceiptHead>?> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _dbSet
           .AsNoTracking()
           .Include(x => x.Parents)
                .Include(x => x.Consignee)
           .Include(x => x.ArrivalType)
           .Include(x => x.StoreReceiptStatus)
                .Include(x => x.StoreReceiptState)
           .Include(x => x.CargoType)
           .Include(x => x.Traffic)
           .Include(x => x.Declaration)
           .Include(x => x.ManifestItem);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<StoreReceiptHead>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<StoreReceiptHead>?> GetPagedFilteredAsync(
            int pageNumber, int pageSize, string? search, DateTime? dateFrom, DateTime? dateTo,
            Guid? consigneeId, Guid? consigneeRepId, Guid? trafficId, Guid? cargoTypeId, string? arrivalTypeCode)
        {
            IQueryable<StoreReceiptHead> query = _dbSet.AsNoTracking()
                .Include(x => x.Parents)
                .Include(x => x.Consignee)
                .Include(x => x.ConsigneeRep)
                .Include(x => x.ArrivalType)
                .Include(x => x.StoreReceiptStatus)
                .Include(x => x.StoreReceiptState)
                .Include(x => x.CargoType)
                .Include(x => x.Traffic)
                .Include(x => x.Declaration)
                .Include(x => x.ManifestItem);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.IPASStoreReceiptNo.Contains(term) ||
                    x.VoyageNoticeNo.Contains(term) ||
                    (x.Declaration != null && x.Declaration.IpasDeclarationNo != null && x.Declaration.IpasDeclarationNo.Contains(term)) ||
                    (x.ManifestItem != null && x.ManifestItem.ManifestNo.Contains(term)));
            }
            if (dateFrom.HasValue) query = query.Where(x => x.IssueDate >= dateFrom.Value.Date);
            if (dateTo.HasValue)
            {
                var endExclusive = dateTo.Value.Date.AddDays(1);
                query = query.Where(x => x.IssueDate < endExclusive);
            }
            if (consigneeId.HasValue) query = query.Where(x => x.ConsigneeId == consigneeId.Value);
            if (consigneeRepId.HasValue) query = query.Where(x => x.ConsigneeRepId == consigneeRepId.Value);
            if (trafficId.HasValue) query = query.Where(x => x.TrafficId == trafficId.Value);
            if (cargoTypeId.HasValue) query = query.Where(x => x.CargoTypeId == cargoTypeId.Value);
            if (!string.IsNullOrWhiteSpace(arrivalTypeCode))
                query = query.Where(x => x.ArrivalType.Code == arrivalTypeCode);

            var totalCount = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<StoreReceiptHead>
            { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }

        public async Task<PagedResult<StoreExitReceiptLookupDto>> GetForStoreExitLookupAsync(
            string terminalCode,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            IQueryable<StoreReceiptHead> query = _dbSet
                .AsNoTracking()
                .Where(x => x.TerminalCode == terminalCode);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.IPASStoreReceiptNo.Contains(term)
                    || x.VoyageNoticeNo.Contains(term)
                    || (x.Declaration != null
                        && x.Declaration.IpasDeclarationNo != null
                        && x.Declaration.IpasDeclarationNo.Contains(term))
                    || (x.ManifestItem != null && x.ManifestItem.ManifestNo.Contains(term)));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var pagedReceipts = query
                .OrderByDescending(x => x.IssueDate)
                .ThenByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            var pageReceiptIds = pagedReceipts.Select(receipt => receipt.Id);
            var storeNamesByReceipt = _context.Set<StoreReceiptOperation>()
                .AsNoTracking()
                .Where(operation => pageReceiptIds.Contains(operation.StoreReceiptHeadId))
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

            var items = await (
                from receipt in pagedReceipts
                join storeGroup in storeNamesByReceipt
                    on receipt.Id equals storeGroup.StoreReceiptHeadId into receiptStores
                from storeNames in receiptStores.DefaultIfEmpty()
                select new StoreExitReceiptLookupDto
                {
                    Id = receipt.Id,
                    IpasStoreReceiptId = receipt.IPASStoreReceiptId,
                    IpasStoreReceiptNo = receipt.IPASStoreReceiptNo,
                    ArrivalTypeCode = receipt.ArrivalType.Code,
                    ArrivalTypeName = receipt.ArrivalType.Name,
                    ConsigneeName = receipt.Consignee.Name,
                    StoreNames = storeNames == null ? null : storeNames.StoreNames,
                    CargoTypeName = receipt.CargoType.Name,
                    IpasDeclarationNo = receipt.Declaration == null
                        ? null
                        : receipt.Declaration.IpasDeclarationNo,
                    VoyageNoticeNo = receipt.VoyageNoticeNo
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<StoreExitReceiptLookupDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async override Task<StoreReceiptHead?> GetAsync(Guid id)
        {
            return await _dbSet
                        .AsNoTracking()
                        .Include(x => x.Parents)
                .Include(x => x.Consignee)
                       .Include(x => x.ArrivalType)
                       .Include(x => x.StoreReceiptStatus)
                .Include(x => x.StoreReceiptState)
                       .Include(x => x.CargoType)
                       .Include(x => x.Traffic)
                       .Include(x => x.Declaration)
                       .Include(x => x.ManifestItem)
                       .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<StoreReceiptHead?> GetForAllocationAsync(Guid id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.StoreReceiptGoods).ThenInclude(x => x.Commodity)
                .Include(x => x.StoreReceiptGoods).ThenInclude(x => x.Package)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.Container)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods).ThenInclude(x => x.Commodity)
                .Include(x => x.StoreReceiptContainers).ThenInclude(x => x.StoreReceiptContainerGoods).ThenInclude(x => x.Package)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}
