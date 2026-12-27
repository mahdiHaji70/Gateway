using TDM.Domain.Entities;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface IThroughTransportRepository : IRepository<ThroughTransport>
    {
        Task<ThroughTransport?> GetByIpasIdAsync(string terminalCode, Guid ipasId, CancellationToken cancellationToken = default);
        Task<List<ThroughTransportAgreementNumberDto>> GetExistingAgreementsAsync(
            string terminalCode, List<Guid> ipasIds, List<string> numbers, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(string terminalCode, Guid ipasThroughTransportId, string no, CancellationToken cancellationToken);
    }
}
