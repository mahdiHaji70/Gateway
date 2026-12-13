using ExternalIntegration.Service.Application.DTOs;
using ExternalIntegration.Service.Domain.Entities;

namespace ExternalIntegration.Service.Application.Abstractions
{
    public interface IManifestRepository : IRepository<Manifest>
    {
        Task<DateTime> GetLastDateAsync(string terminalCode);
        Task<IEnumerable<ManifestNoticeToApproveDto>> GetManifestsNoticeNoToApprove(string terminalCode, string? search);
        Task<List<Manifest>> GetByNoticeNoAsync(
            string noticeNo, string terminalCode, CancellationToken cancellationToken = default);
        Task<Manifest?> GetManifestById(Guid id);
        Task<bool> ApproveManifestAsync(Guid id);
    }
}
