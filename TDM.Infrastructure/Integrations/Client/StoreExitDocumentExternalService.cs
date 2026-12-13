using TDM.Application.Doc.StoreReceipts.Commands.SendVesselLoadingToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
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

        public async Task<SendLandExitDeliveryToIpasResponse> SendLandExitDeliveryToIpas(
            SendLandExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default)
        {
            var dto = SendLandExitDeliveryToIpasMapper.Map(request);
            var response = await _requestExecutor.PostAsync<SendLandExitDeliveryResultDto>(
                "PMO", "SendDelivery", dto, cancellationToken);

            var result = new SendLandExitDeliveryToIpasResponse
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

        public async Task<SendVesselLoadingToIpasResponse> SendVesselLoadingToIpas(
            SendVesselLoadingToIpasRequest request,
            CancellationToken cancellationToken = default)
        {
            var dto = SendVesselLoadingToIpasMapper.Map(request);

            var response = await _requestExecutor.PostAsync<Guid>(
                "PMO", "SendVesselLoading", dto, cancellationToken);

            var result = new SendVesselLoadingToIpasResponse
            {
                StoreExitDocumentId = request.StoreExitDocumentId
            };

            if (!ExternalResponseHelper.TryEnsureSuccess(response, "Send IPAS Vessel Loading", out var errorMessage))
            {
                result.ErrorMessage = errorMessage;
                return result;
            }

            return SendVesselLoadingToIpasMapper.Map(response.Data, request.StoreExitDocumentId);
        }

        public async Task<SendSeaExitDeliveryToIpasResponse> SendSeaExitDeliveryToIpas(
            SendSeaExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default)
        {
            var dto = SendSeaExitDeliveryToIpasMapper.Map(request);

            var response = await _requestExecutor.PostAsync<Guid>(
                "PMO", "SendTallySubmission", dto, cancellationToken);

            var result = new SendSeaExitDeliveryToIpasResponse
            {
                StoreExitDocumentId = request.StoreExitDocumentId
            };

            if (!ExternalResponseHelper.TryEnsureSuccess(response, "Send IPAS Sea Exit Delivery", out var errorMessage))
            {
                result.ErrorMessage = errorMessage;
                return result;
            }

            return SendSeaExitDeliveryToIpasMapper.Map(response.Data, request.StoreExitDocumentId);
        }

        public async Task<SendThroughTransportExitDeliveryToIpasResponse> SendThroughTransportExitDeliveryToIpas(
            SendThroughTransportExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default)
        {
            var dto = SendThroughTransportExitDeliveryToIpasMapper.Map(request);

            var response = await _requestExecutor.PostAsync<Guid>(
                "PMO", "SendThroughTransportDelivery", dto, cancellationToken);

            var result = new SendThroughTransportExitDeliveryToIpasResponse
            {
                StoreExitDocumentId = request.StoreExitDocumentId
            };

            if (!ExternalResponseHelper.TryEnsureSuccess(response, "Send IPAS Through Transport Exit Delivery", out var errorMessage))
            {
                result.ErrorMessage = errorMessage;
                return result;
            }

            return SendThroughTransportExitDeliveryToIpasMapper.Map(response.Data, request.StoreExitDocumentId);
        }

    }
}
