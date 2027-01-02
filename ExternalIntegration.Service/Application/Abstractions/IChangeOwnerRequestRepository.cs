using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface IChangeOwnerRequestRepository : IRepository<ChangeOwnerRequest>
    {
        Task<List<ChangeOwnerRequest>> GetByTerminalCodeAsync(string terminalCode, bool isApproved, CancellationToken cancellationToken = default);
        Task UpdateChangeOwnerRequestApprovalAsync(Guid requestId, string terminalCode, bool isApproved);
        Task<ChangeOwnerRequest?> GetByRequestIdAsync(Guid requestId, string terminalCode);
        Task<List<ChangeOwnerRequest>> FilterUnpersistedAsync(IEnumerable<ChangeOwnerRequest> requests, string terminalCode);
    }
}
