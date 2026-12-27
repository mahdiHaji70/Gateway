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

        public async Task<ThroughTransportDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<ThroughTransportResponse>(
                "TDM", "GetThroughTransportById", new { Id = id }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetThroughTransportById");

            if (response.Data == null)
                throw new InvalidOperationException($"Through transport '{id}' was not returned by the gateway.");

            var agreement = ThroughTransportMapper.Map(response.Data);
            return agreement;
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
