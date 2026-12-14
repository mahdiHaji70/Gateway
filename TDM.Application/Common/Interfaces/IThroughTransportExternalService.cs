using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface IThroughTransportExternalService
    {
        Task<List<ThroughTransportDto>> GetThroughTransportAgreementNumbers(
            string terminalCode, string? search, CancellationToken cancellationToken = default);
    }
}
