using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.Commands.SendIpasStoreAllocation;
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

        public async Task<List<StoreReceiptHeadDto>> GetStoreReceiptsByRequestId(
            Guid requestId, string terminalCode, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<IpasStoreReceiptResponseDto>>(
                "TDM", "GetStoreReceiptsByRequestId", new { requestId, terminalCode }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetStoreReceiptsByRequestId");
            return StoreReceiptMapper.Map(response.Data ?? new List<IpasStoreReceiptResponseDto>());
        }

        public async Task<bool> ConfirmWarehouseReceiptRequest(
            WarehouseReceiptRequestConfirmationDto dto, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.PostAsync<bool>(
                "PMO", "ConfirmWarehouseReceiptRequest", dto, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "ConfirmWarehouseReceiptRequest");
            return response.Data;
        }

        public async Task<List<SplitRequestDto>> GetSplitRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<SplitRequestDto>>(
                "TDM", "GetSplitRequests", new { terminalCode, isApproved }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetSplitRequests");
            return response.Data ?? new List<SplitRequestDto>();
        }

        public async Task<List<ConsolidateRequestDto>> GetConsolidateRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<ConsolidateRequestDto>>(
                "TDM", "GetConsolidateRequests", new { terminalCode, isApproved }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetConsolidateRequests");
            return response.Data ?? new List<ConsolidateRequestDto>();
        }

        public async Task<List<ChangeOwnerRequestDto>> GetChangeOwnerRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<ChangeOwnerRequestDto>>(
                "TDM", "GetChangeOwnerRequests", new { terminalCode, isApproved }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetChangeOwnerRequests");
            return response.Data ?? new List<ChangeOwnerRequestDto>();
        }

        public async Task<Guid> SendStoreReceiptRevisionToIpas(StoreReceiptRevisionDto dto, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.PostAsync<Guid>("PMO", "SendStoreReceiptRevision", dto, cancellationToken);
            ExternalResponseHelper.EnsureSuccess(response, "SendStoreReceiptRevision");
            if (response.Data == Guid.Empty)
                throw new InvalidOperationException("The revision service did not return a request id.");
            return response.Data;
        }

        public async Task<Guid> SendStoreReceiptDimensionsRevisionToIpas(StoreReceiptDimensionsRevisionDto dto, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.PostAsync<Guid>("PMO", "SendStoreReceiptDimensionsRevision", dto, cancellationToken);
            ExternalResponseHelper.EnsureSuccess(response, "SendStoreReceiptDimensionsRevision");
            if (response.Data == Guid.Empty)
                throw new InvalidOperationException("The revision service did not return a request id.");
            return response.Data;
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
