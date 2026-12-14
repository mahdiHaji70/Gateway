using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface IThroughTransportRepository : IRepository<ThroughTransport>
    {
        Task<List<ThroughTransport>> GetNumbersAsync(
            string terminalCode, string? search, CancellationToken cancellationToken = default);
        Task<DateTime> GetLastDateAsync(string terminalCode);
    }
}
