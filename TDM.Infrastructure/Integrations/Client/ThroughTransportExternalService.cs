using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.ThroughTransports.DTOs;
using TDM.Infrastructure.Integrations.Helpers;
using TDM.Infrastructure.Integrations.Mapper;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Client
{
    public class ThroughTransportExternalService : IThroughTransportExternalService
    {
        private readonly IRequestExecutor _requestExecutor;

        public ThroughTransportExternalService(IRequestExecutor requestExecutor)
        {
            _requestExecutor = requestExecutor;
        }

        public async Task<List<ThroughTransportDto>> GetThroughTransportAgreementNumbers(
            string terminalCode, string? search, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<ThroughTransportResponse>>(
                "TDM", "GetThroughTransportAgreementNumbers", new { TerminalCode = terminalCode, Search = search }, cancellationToken);
            ExternalResponseHelper.EnsureSuccess(response, "GetThroughTransportAgreementNumbers");
            return ThroughTransportMapper.Map(response.Data!);
        }
    }
}
