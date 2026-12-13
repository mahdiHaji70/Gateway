using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Domain.Entities;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class ThroughTransportDischargeRepository : Repository<ThroughTransportDischarge>, IThroughTransportDischargeRepository
    {
        public ThroughTransportDischargeRepository(TDMDbContext context) : base(context) { }

        private IQueryable<ThroughTransportDischarge> WithDetails()
            => _dbSet.Include(x => x.Store)
                .Include(x => x.ThroughTransport).ThenInclude(x => x.Voyage)
                .Include(x => x.ThroughTransportGood).ThenInclude(x => x!.Commodity)
                .Include(x => x.ThroughTransportGood).ThenInclude(x => x!.Package)
                .Include(x => x.ThroughTransportContainer).ThenInclude(x => x!.Container).ThenInclude(x => x.ContainerTypeAndSize);

        public Task<ThroughTransportDischarge?> GetForDetailsAsync(Guid id, CancellationToken cancellationToken = default)
            => WithDetails().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<PagedResult<ThroughTransportDischarge>> GetPagedFilteredAsync(int pageNumber, int pageSize,
            string? search, DateTime? dateFrom, DateTime? dateTo, Guid? throughTransportId, Guid? storeId, Guid? containerId,
            CancellationToken cancellationToken = default)
        {
            var query = WithDetails().AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.ThroughTransport.No.Contains(term)
                    || (x.ThroughTransportContainer != null && x.ThroughTransportContainer.Container.No.Contains(term)));
            }
            if (dateFrom.HasValue) query = query.Where(x => x.DischargeDate >= dateFrom.Value.Date);
            if (dateTo.HasValue)
            {
                var end = dateTo.Value.Date.AddDays(1);
                query = query.Where(x => x.DischargeDate < end);
            }
            if (throughTransportId.HasValue) query = query.Where(x => x.ThroughTransportId == throughTransportId);
            if (storeId.HasValue) query = query.Where(x => x.StoreId == storeId.Value);
        if (containerId.HasValue) query = query.Where(x => x.ThroughTransportContainer != null && x.ThroughTransportContainer.ContainerId == containerId);
            var count = await query.CountAsync(cancellationToken);
            var items = await query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return new PagedResult<ThroughTransportDischarge> { Items = items, TotalCount = count, PageNumber = pageNumber, PageSize = pageSize };
        }

        public Task<List<ThroughTransportDischarge>> GetByThroughTransportIdAsync(Guid throughTransportId, CancellationToken cancellationToken = default)
            => WithDetails().AsNoTracking().Where(x => x.ThroughTransportId == throughTransportId)
                .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id).ToListAsync(cancellationToken);

        public Task<List<ThroughTransportDischarge>> GetUnsentThroughTransportDischargesToIpasAsync(Guid throughTransportId, CancellationToken cancellationToken = default)
            => WithDetails().Where(x => x.ThroughTransportId == throughTransportId && x.IpasThroughTransportDischargeId == null)
                .OrderBy(x => x.DischargeDate).ThenBy(x => x.Id).ToListAsync(cancellationToken);

        public Task<bool> ExistsByThroughTransportContainerIdAsync(Guid throughTransportContainerId, Guid? excludedId = null, CancellationToken cancellationToken = default)
            => _dbSet.AnyAsync(x => x.ThroughTransportContainerId == throughTransportContainerId
                && (!excludedId.HasValue || x.Id != excludedId.Value), cancellationToken);
        public async Task<List<GroupedThroughTransportDischargeDto>> GetGroupedAsync(
            Guid throughTransportId,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.ThroughTransportId == throughTransportId
                    && x.IpasThroughTransportDischargeId != null)
                .GroupBy(x => new
                {
                    x.TerminalCode,
                    x.StoreId,
                    StoreName = x.Store == null ? null : x.Store.Name,
                    x.ThroughTransportId,
                    ThroughTransportNo = x.ThroughTransport.No,
                    x.ThroughTransportGoodId,
                    x.ThroughTransportContainerId,
                    ContainerNo = x.ThroughTransportContainer == null
                        ? null
                        : x.ThroughTransportContainer.Container.No,
                    x.DischargeDate,
                    x.Width,
                    x.Height,
                    x.Length,
                    x.IsNonPalletized,
                    x.IsDamaged,
                    x.IsVoluminous,
                    x.IsDangerous,
                    x.DangerousCode,
                    x.Classification,
                    x.IgnitionTemperature,
                    x.IgnitionTemperatureUnit,
                    x.IpasThroughTransportDischargeId,
                    x.IpasThroughTransportDischargeReceivedAt,
                    x.UnitWeight
                })
                .Select(group => new GroupedThroughTransportDischargeDto
                {
                    TerminalCode = group.Key.TerminalCode,
                    StoreId = group.Key.StoreId,
                    StoreName = group.Key.StoreName,
                    ThroughTransportId = group.Key.ThroughTransportId,
                    ThroughTransportNo = group.Key.ThroughTransportNo,
                    ThroughTransportGoodId = group.Key.ThroughTransportGoodId,
                    ThroughTransportContainerId = group.Key.ThroughTransportContainerId,
                    ContainerNo = group.Key.ContainerNo,
                    DischargeDate = group.Key.DischargeDate,
                    PackNB = group.Sum(x => x.PackNB),
                    Weight = group.Sum(x => x.Weight),
                    Volume = group.Sum(x => x.Volume),
                    Width = group.Key.Width,
                    Height = group.Key.Height,
                    Length = group.Key.Length,
                    IsNonPalletized = group.Key.IsNonPalletized,
                    IsDamaged = group.Key.IsDamaged,
                    IsVoluminous = group.Key.IsVoluminous,
                    IsDangerous = group.Key.IsDangerous,
                    DangerousCode = group.Key.DangerousCode,
                    Classification = group.Key.Classification,
                    IgnitionTemperature = group.Key.IgnitionTemperature,
                    IgnitionTemperatureUnit = group.Key.IgnitionTemperatureUnit,
                    IpasThroughTransportDischargeId = group.Key.IpasThroughTransportDischargeId,
                    IpasThroughTransportDischargeReceivedAt = group.Key.IpasThroughTransportDischargeReceivedAt,
                    UnitWeight = group.Key.UnitWeight,
                    IsSend = group.Key.IpasThroughTransportDischargeId != null
                })
                .ToListAsync(cancellationToken);
        }

    }
}
