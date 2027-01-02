using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface IConsolidateRequestRepository : IRepository<ConsolidateRequest>
    {
        Task UpdateConsolidateRequestApprovalAsync(Guid requestId, string terminalCode, bool isApproved);
        Task<ConsolidateRequest?> GetByRequestIdAsync(Guid requestId, string terminalCode);
        Task<List<ConsolidateRequest>> FilterUnpersistedAsync(IEnumerable<ConsolidateRequest> requests, string terminalCode);
    }
}
