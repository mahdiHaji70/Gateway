using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface ISplitRequestRepository : IRepository<SplitRequest>
    {
        Task<List<SplitRequest>> GetByTerminalCodeAsync(string terminalCode, bool isApproved, CancellationToken cancellationToken = default);
        Task UpdateSplitRequestApprovalAsync(Guid requestId, string terminalCode, bool isApproved);
        Task<SplitRequest?> GetByRequestIdAsync(Guid requestId, string terminalCode);
        Task<List<SplitRequest>> FilterUnpersistedAsync(IEnumerable<SplitRequest> requests, string terminalCode);
    }
}
