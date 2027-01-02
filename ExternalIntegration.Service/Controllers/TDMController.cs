using ExternalIntegration.Service.Application.DTOs;
using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Sync.DTOs;
using ExternalIntegration.Service.Sync.TDM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIntegration.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TDMController : ControllerBase
    {
        private readonly ITDMSyncService _tdmSyncService;

        public TDMController(ITDMSyncService tdmSyncService)
        {
            _tdmSyncService = tdmSyncService;
        }
        [HttpGet("GetStoreReceiptsByRequestId")]
        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptsByRequestId(
            [FromQuery] Guid requestId,
            [FromQuery] string terminalCode,
            CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetStoreReceiptsByRequestId(requestId, terminalCode, cancellationToken);
        }

        [HttpGet("GetChangeOwnerRequests")]
        public async Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(
            [FromQuery] string terminalCode,
            [FromQuery] bool isApproved = false,
            CancellationToken cancellationToken = default)
        {
            return await _tdmSyncService.GetChangeOwnerRequests(terminalCode, isApproved, cancellationToken);
        }

        [HttpGet("GetConsolidateRequests")]
        public async Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(
            [FromQuery] string terminalCode,
            [FromQuery] bool isApproved = false,
            CancellationToken cancellationToken = default)
        {
            return await _tdmSyncService.GetConsolidateRequests(terminalCode, isApproved, cancellationToken);
        }

        [HttpGet("GetSplitRequests")]
        public async Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(
            [FromQuery] string terminalCode,
            [FromQuery] bool isApproved = false,
            CancellationToken cancellationToken = default)
        {
            return await _tdmSyncService.GetSplitRequests(terminalCode, isApproved, cancellationToken);
        }

        [HttpGet("GetGoodwayBillByStorageAgreementId")]
        public async Task<Response<IEnumerable<GoodwayBillDto>>> GetGoodwayBillByStorageAgreementId([FromQuery] Guid storageAgreementId, [FromQuery] string terminalCode)
        {
            return await _tdmSyncService.GetGoodwayBillByStorageAgreementId(storageAgreementId, terminalCode);
        }
        [HttpGet("GetIssueRequestByStorageAgreementNo")]
        public async Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequestByStorageAgreementNo([FromQuery] string storageAgreementNo)
        {
            return await _tdmSyncService.GetIssueRequest(storageAgreementNo);
        }
        [HttpGet("GetStoreReceiptByStorageAgreementNo")]
        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptByStorageAgreementNo([FromQuery] string storageAgreementNo)
        {
            return await _tdmSyncService.GetStoreReceiptByStorageAgreementNo(storageAgreementNo);
        }

        [HttpGet("GetStoreReceiptByBillOfLadingId")]
        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptByBillOfLadingId(
            [FromQuery] Guid billOfLadingId,
            CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetStoreReceiptByBillOfLadingId(
                billOfLadingId,
                cancellationToken);
        }

        [HttpGet("GetStoreReceiptByNo")]
        public async Task<Response<StoreReceiptDto>> GetStoreReceiptByNo([FromQuery] string no)
        {
            return await _tdmSyncService.GetStoreReceiptByNo(no);
        }

        [HttpGet("GetTallyQuantityVariance")]
        public async Task<Response<IEnumerable<TallyQuantityVarianceDto>>> GetTallyQuantityVariance(
            [FromQuery] Guid voyageId,
            CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetTallyQuantityVariance(voyageId, cancellationToken);
        }

        [HttpGet("GetVesselLoadingPermitRequest")]
        public async Task<Response<VesselLoadingPermitResultDto>> GetVesselLoadingPermitRequest(
            [FromQuery] Guid warehouseReceiptId)
        {
            return await _tdmSyncService.GetVesselLoadingPermitRequest(warehouseReceiptId);
        }

        [HttpGet("GetLoadingPermitRequest")]
        public async Task<Response<LoadingPermitDto>> GetLoadingPermitRequest(
            [FromQuery] Guid warehouseReceiptId)
        {
            return await _tdmSyncService.GetLoadingPermitRequest(warehouseReceiptId);
        }

        [HttpGet("GetApprovedVesselLoadingPermits")]
        public async Task<Response<IEnumerable<VesselLoadingPermitDto>>> GetApprovedVesselLoadingPermits(
            [FromQuery] Guid warehouseReceiptId)
        {
            return await _tdmSyncService.GetApprovedVesselLoadingPermits(warehouseReceiptId);
        }

        [HttpGet("GetApprovedLoadingPermits")]
        public async Task<Response<IEnumerable<LoadingPermitDto>>> GetApprovedLoadingPermits(
            [FromQuery] Guid warehouseReceiptId)
        {
            return await _tdmSyncService.GetApprovedLoadingPermits(warehouseReceiptId);
        }

        [HttpGet("GetVesselLoadingListByPermitId")]
        public async Task<Response<VesselLoadingListDto>> GetVesselLoadingListByPermitId(
            [FromQuery] Guid permitId,
            CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetVesselLoadingListByPermitId(permitId, cancellationToken);
        }

        [HttpGet("GetDischargePermitsLastDate")]
        public async Task<Response<DateTime>> GetDischargePermitsLastDate([FromQuery] string terminalCode)
        {
            return await _tdmSyncService.GetDischargePermitsLastDate(terminalCode);
        }

        [HttpGet("GetGoodwayBillsLastDate")]
        public async Task<Response<DateTime>> GetGoodwayBillsLastDate([FromQuery] string terminalCode)
        {
            return await _tdmSyncService.GetGoodwayBillsLastDate(terminalCode);
        }

        [HttpGet("GetIssueRequestsLastDate")]
        public async Task<Response<DateTime>> GetIssueRequestsLastDate([FromQuery] string terminalCode)
        {
            return await _tdmSyncService.GetIssueRequestsLastDate(terminalCode);
        }

        [HttpGet("GetVoyagesFromDate")]
        public async Task<Response<IEnumerable<VoyageDto>>> GetVoyagesFromDate(
            [FromQuery] DateTime lastDate,
            CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetVoyagesFromDate(lastDate, cancellationToken);
        }

        [HttpGet("GetVoyagesLastDate")]
        public async Task<Response<DateTime>> GetVoyagesLastDate()
        {
            return await _tdmSyncService.GetVoyagesLastDate();
        }

        [HttpGet("GetStoreReceiptsLastDate")]
        public async Task<Response<DateTime>> GetStoreReceiptsLastDate([FromQuery] string terminalCode)
        {
            return await _tdmSyncService.GetStoreReceiptsLastDate(terminalCode);
        }
        [HttpGet("GetIssueRequestByRequestId")]
        public async Task<Response<IssueRequestDto>> GetIssueRequestByRequestId(
            [FromQuery] Guid requestId, CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetIssueRequestByRequestId(requestId, cancellationToken);
        }

        [HttpGet("GetIssueRequestById")]
        public async Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequestById([FromQuery] Guid id)
        {
            return await _tdmSyncService.GetIssueRequestById(id);
        }

        [HttpGet("GetManifestsNoticeNoToApprove")]
        public async Task<Response<IEnumerable<ManifestNoticeToApproveDto>>> GetManifestsNoticeNoToApprove(
            [FromQuery] string terminalCode,
            [FromQuery] string? search = null)
        {
            return await _tdmSyncService.GetManifestsNoticeNoToApprove(terminalCode, search);
        }

        [HttpGet("GetThroughTransportAgreementNumbers")]
        public async Task<Response<IEnumerable<ThroughTransportDto>>> GetThroughTransportAgreementNumbers(
            [FromQuery] string terminalCode,
            CancellationToken cancellationToken,
            [FromQuery] string? search = null)
        {
            return await _tdmSyncService.GetThroughTransportAgreementNumbers(terminalCode, search, cancellationToken);
        }

        [HttpGet("GetThroughTransportById")]
        public async Task<Response<ThroughTransportDto>> GetThroughTransportById(
            [FromQuery] Guid id, CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetThroughTransportById(id, cancellationToken);
        }

        [HttpGet("GetManifestByVoyage")]
        public async Task<Response<ManifestDto>> GetManifestByVoyage(
            [FromQuery] string terminalCode, [FromQuery] string noticeNo, [FromQuery] string voyageNo, CancellationToken cancellationToken)
        {
            return await _tdmSyncService.GetManifestByVoyage(terminalCode, noticeNo, voyageNo, cancellationToken);
        }

        [HttpGet("GetManifestById")]
        public async Task<Response<ManifestDto>> GetManifestItemsById([FromQuery] Guid id)
        {
            return await _tdmSyncService.GetManifestById(id);
        }

        [HttpGet("ApproveManifestAsync")]
        public async Task<Response<bool>> ApproveManifestAsync([FromQuery] Guid id)
        {
            return await _tdmSyncService.ApproveManifestAsync(id);
        }

        [HttpGet("GetManifestChanges")]
        public async Task<Response<IEnumerable<ManifestChangeDto>>> GetManifestChanges([FromQuery] string terminalCode)
        {
            return await _tdmSyncService.GetManifestChangesByTerminalCode(terminalCode);
        }
    }
}
