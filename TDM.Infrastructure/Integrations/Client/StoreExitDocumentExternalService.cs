using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas;
using TDM.Infrastructure.Integrations.Helpers;
using TDM.Infrastructure.Integrations.Mapper;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Client
{
    public class StoreExitDocumentExternalService : IStoreExitDocumentExternalService
    {
        private readonly IRequestExecutor _requestExecutor;

        public StoreExitDocumentExternalService(IRequestExecutor requestExecutor)
        {
            _requestExecutor = requestExecutor;
        }

        public async Task<SendLandExitDeliveryToIpasCommandResponse> SendLandExitDeliveryToIpas(
            SendLandExitDeliveryToIpasCommandRequest request,
            CancellationToken cancellationToken = default)
        {
            var dto = SendLandExitDeliveryToIpasMapper.Map(request);
            var response = await _requestExecutor.PostAsync<SendLandExitDeliveryResultDto>(
                "PMO", "SendDelivery", dto, cancellationToken);

            var result = new SendLandExitDeliveryToIpasCommandResponse
            {
                StoreExitDocumentId = request.StoreExitDocumentId
            };

            if (!ExternalResponseHelper.TryEnsureSuccess(
                    response,
                    "Send IPAS Land Exit Delivery",
                    out var errorMessage))
            {
                result.ErrorMessage = errorMessage;
                return result;
            }

            return SendLandExitDeliveryToIpasMapper.Map(response.Data, request.StoreExitDocumentId);
        }
    }
}
