using TDM.Application.Common.Interfaces;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas;
using TDM.Infrastructure.Integrations.Helpers;
using TDM.Infrastructure.Integrations.Mapper;

namespace TDM.Infrastructure.Integrations.Client
{
    public class ThroughTransportDischargeExternalService : IThroughTransportDischargeExternalService
    {
        private readonly IRequestExecutor _requestExecutor;

        public ThroughTransportDischargeExternalService(IRequestExecutor requestExecutor)
        {
            _requestExecutor = requestExecutor;
        }

        public async Task<List<SendThroughTransportDischargeToIpasResponse>> SendThroughTransportDischargeToIpas(
            List<SendThroughTransportDischargeToIpasRequest> requests, CancellationToken cancellationToken = default)
        {
            var throughTransportDischargesDto = SendThroughTransportDischargeToIpasMapper.Map(requests);
            var responses = new List<SendThroughTransportDischargeToIpasResponse>();

            foreach (var item in throughTransportDischargesDto)
            {
                var response = await _requestExecutor.PostAsync<Guid?>("PMO", "SendVesselDischarge", item, cancellationToken);
                if (!ExternalResponseHelper.TryEnsureSuccess(response, "Send IPAS Vessel Discharge", out var errorMessage))
                    responses.Add(new SendThroughTransportDischargeToIpasResponse
                    {
                        ThroughTransportDischargeId = item.Id,
                        ErrorMessage = errorMessage
                    });
                else
                    responses.Add(new SendThroughTransportDischargeToIpasResponse
                    {
                        ThroughTransportDischargeId = item.Id,
                        IpasThroughTransportDischargeId = response.Data,
                        IsSent = response.Data.HasValue && response.Data != Guid.Empty
                    });
            }
            return responses;
        }
    }
}
