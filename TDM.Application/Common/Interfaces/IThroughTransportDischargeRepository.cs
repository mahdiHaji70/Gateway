using TDM.Domain.Entities;
using TDM.Application.Common.Models;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface IThroughTransportDischargeRepository : IRepository<ThroughTransportDischarge>
    {
        Task<ThroughTransportDischarge?> GetForDetailsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResult<ThroughTransportDischarge>> GetPagedFilteredAsync(int pageNumber, int pageSize,
            string? search, DateTime? dateFrom, DateTime? dateTo, Guid? throughTransportId, Guid? storeId, Guid? containerId,
            CancellationToken cancellationToken = default);
        Task<List<ThroughTransportDischarge>> GetByThroughTransportIdAsync(Guid throughTransportId, CancellationToken cancellationToken = default);
        Task<List<ThroughTransportDischarge>> GetUnsentThroughTransportDischargesToIpasAsync(Guid throughTransportId, CancellationToken cancellationToken = default);
        Task<bool> ExistsByThroughTransportContainerIdAsync(Guid throughTransportContainerId, Guid? excludedId = null, CancellationToken cancellationToken = default);
        Task<List<GroupedThroughTransportDischargeDto>> GetGroupedAsync(Guid throughTransportId, CancellationToken cancellationToken = default);
    }
}
