using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface ITallyQuantityVarianceRepository : IRepository<TallyQuantityVariance>
    {
        Task<List<TallyQuantityVariance>> GetByVoyageIdAsync(
            Guid voyageId, CancellationToken cancellationToken = default);
    }
}
