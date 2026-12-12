using TDM.Domain.Entities;

namespace TDM.Application.Common.Interfaces
{
    public interface IThroughTransportRepository : IRepository<ThroughTransport>
    {
        Task<bool> ExistsAsync(string terminalCode, Guid ipasThroughTransportId, string no, CancellationToken cancellationToken);
    }
}
