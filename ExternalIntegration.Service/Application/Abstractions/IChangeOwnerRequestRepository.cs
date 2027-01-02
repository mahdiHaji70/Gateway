using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface IChangeOwnerRequestRepository : IRepository<ChangeOwnerRequest>
    {
        Task UpdateChangeOwnerRequestApprovalAsync(Guid requestId, string terminalCode, bool isApproved);
        Task<ChangeOwnerRequest?> GetByRequestIdAsync(Guid requestId, string terminalCode);
        Task<List<ChangeOwnerRequest>> FilterUnpersistedAsync(IEnumerable<ChangeOwnerRequest> requests, string terminalCode);
    }
}
