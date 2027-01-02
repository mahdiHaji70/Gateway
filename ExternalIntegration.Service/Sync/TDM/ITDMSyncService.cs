using ExternalIntegration.Service.Application.DTOs;
using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Sync.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIntegration.Service.Sync.TDM
{
    public interface ITDMSyncService
    {
        Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptsByRequestId(
            Guid requestId, string terminalCode, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<GoodwayBillDto>>> GetGoodwayBillByStorageAgreementId(Guid storageAgreementId,string terminalCode);
        Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequest(string storageAgreementNo);
        Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptByStorageAgreementNo(string storageAgreementNo);
        Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptByBillOfLadingId(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default);
        Task<Response<StoreReceiptDto>> GetStoreReceiptByNo(string no);
        Task<Response<DateTime>> GetDischargePermitsLastDate(string terminalCode);
        Task<Response<DateTime>> GetGoodwayBillsLastDate(string terminalCode);
        Task<Response<DateTime>> GetIssueRequestsLastDate(string terminalCode);
        Task<Response<IEnumerable<VoyageDto>>> GetVoyagesFromDate(DateTime lastDate, CancellationToken cancellationToken = default);
        Task<Response<DateTime>> GetVoyagesLastDate();
        Task<Response<DateTime>> GetStoreReceiptsLastDate(string terminalCode);
        Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequestById(Guid id);
        Task<Response<IEnumerable<ManifestNoticeToApproveDto>>> GetManifestsNoticeNoToApprove(string terminalCode, string? search);
        Task<Response<IssueRequestDto>> GetIssueRequestByRequestId(Guid requestId, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<ThroughTransportDto>>> GetThroughTransportAgreementNumbers(
            string terminalCode, string? search, CancellationToken cancellationToken = default);
        Task<Response<ManifestDto>> GetManifestById(Guid id);
        Task<Response<ThroughTransportDto>> GetThroughTransportById(Guid id, CancellationToken cancellationToken = default);
        Task<Response<ManifestDto>> GetManifestByVoyage(string terminalCode, string noticeNo, string voyageNo, CancellationToken cancellationToken = default);
        Task<Response<bool>> ApproveManifestAsync(Guid id);
        Task<Response<IEnumerable<ManifestChangeDto>>> GetManifestChangesByTerminalCode(string terminalCode);
        Task<Response<IEnumerable<TallyQuantityVarianceDto>>> GetTallyQuantityVariance(
            Guid voyageId, CancellationToken cancellationToken = default);
        Task<Response<VesselLoadingPermitResultDto>> GetVesselLoadingPermitRequest(Guid warehouseReceiptId);
        Task<Response<LoadingPermitDto>> GetLoadingPermitRequest(Guid warehouseReceiptId);
        Task<Response<IEnumerable<VesselLoadingPermitDto>>> GetApprovedVesselLoadingPermits(Guid warehouseReceiptId);
        Task<Response<IEnumerable<LoadingPermitDto>>> GetApprovedLoadingPermits(Guid warehouseReceiptId);
        Task<Response<VesselLoadingListDto>> GetVesselLoadingListByPermitId(Guid permitId, CancellationToken cancellationToken = default);
    }
}
