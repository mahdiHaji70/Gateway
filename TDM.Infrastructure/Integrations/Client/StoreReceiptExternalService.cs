using TDM.Application.Doc.StoreReceipts.Commands.SendVesselLoadingToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.Commands.SendIpasStoreAllocation;
using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceiptByStorageAgreementNo;
using TDM.Infrastructure.Integrations.Helpers;
using TDM.Infrastructure.Integrations.Mapper;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Client
{
    public class StoreReceiptExternalService : IStoreReceiptExternalService
    {
        private readonly IRequestExecutor _requestExecutor;

        public StoreReceiptExternalService(IRequestExecutor requestExecutor)
        {
            _requestExecutor = requestExecutor;
        }

        public async Task<List<StoreReceiptHeadDto>> GetStoreReceipts(
            string ipasDeclarationNo,
            CancellationToken cancellationToken)
        {
            var response = await _requestExecutor.GetAsync<List<IpasStoreReceiptResponseDto>>(
                "TDM", "GetStoreReceiptByStorageAgreementNo",
                new { storageAgreementNo = ipasDeclarationNo }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetStoreReceiptByStorageAgreementNo");
            return StoreReceiptMapper.Map(response.Data!);
        }

        public async Task<List<StoreReceiptHeadDto>> GetStoreReceiptByBillOfLadingId(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<IpasStoreReceiptResponseDto>>(
                "TDM", "GetStoreReceiptByBillOfLadingId", new { billOfLadingId }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetStoreReceiptByBillOfLadingId");
            var receipts = StoreReceiptMapper.Map(response.Data!);
            foreach (var receipt in receipts)
                receipt.DeclarationId = null;

            return receipts;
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

        public async Task<SendIpasStoreAllocationResponse> SendIpasStoreAllocation(
            SendIpasStoreAllocationRequest request,
            CancellationToken cancellationToken = default)
        {
            var dto = SendStoreAllocationToIpasMapper.Map(request);
            var response = await _requestExecutor.PostAsync<bool>("PMO", "WReceiptsAllocation", dto, cancellationToken);
            if (!ExternalResponseHelper.TryEnsureSuccess(response, "Send IPAS Store Allocation", out var errorMessage))
            {
                return new SendIpasStoreAllocationResponse
                {
                    StoreReceiptId = request.StoreReceiptId,
                    ErrorMessage = errorMessage,
                    IsSent = false
                };
            }

            return new SendIpasStoreAllocationResponse
            {
                StoreReceiptId = request.StoreReceiptId,
                IsSent = response.Data
            };
        }
    }
}
