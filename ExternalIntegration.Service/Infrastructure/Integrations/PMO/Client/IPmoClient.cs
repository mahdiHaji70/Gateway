using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Responses;
using ExternalIntegration.Service.Sync.DTOs;

namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Client
{
    public interface IPmoClient
    {
        Task<Response<bool>> ConfirmWarehouseReceiptRequest(WarehouseReceiptRequestConfirmationDto dto);
        Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(SplitRequestQueryDto dto);
        Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(ConsolidateRequestQueryDto dto);
        Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(ChangeOwnerRequestQueryDto dto);
        Task<Response<IEnumerable<GoodwayBillResponseDto>>> GetGoodwayBill(PmoDateRangeDto dto);
        Task<Response<CreateStorageAgreementResponseDto>> CreateStorageAgreement(CreateStorageAgreementRequestDto dto);
        Task<Response<StorageAgreementResponseDto>> GetStorageAgreement(GetStorageAgreementDto dto);
        Task<Response<bool>> DeleteStorageAgreement(DeleteStorageAgreementDto dto);
        Task<Response<IEnumerable<DischargePermitResponseDto>>> GetDischargePermit(PmoDateRangeDto dto);
        Task<Response<Guid>> TruckTerminalDischarge(TruckTerminalDischargeRequestDto dto);
        Task<Response<IEnumerable<IssueRequestResponseDto>>> GetIssueRequest(PmoDateRangeDto dto);
        Task<Response<GetDataWithPagingDto<VoyageResponseDto>>> GetVoyages(PmoDateRangeWithPagingDto dto);
        Task<Response<VoyageResponseDto>> GetVoyageByNoticeNo(VoyageByNoticeNoRequestDto dto);
        Task<Response<string>> IssueRequestConfirmation(IssueRequestConfirmationRequestDto dto);
        Task<Response<IEnumerable<StoreReceiptResponseDto>>> GetStoreReceipts(PmoDateRangeWithPagingDto dto);
        Task<Response<bool>> SendStoreReceiptAllocation(SendStoreReceiptAllocationRequestDto dto);
        Task<Response<bool>> SendWarehouseReceiptAllocation(WarehouseReceiptAllocationRequestDto dto);
        Task<Response<IEnumerable<ManifestResponseDto>>> GetManifests(PmoDateRangeWithPagingDto dto);
        Task<Response<IEnumerable<ManifestChangeResponseDto>>> GetManifestChanges(PmoDateRangeWithPagingDto dto);
        Task<Response<ManifestResponseDto>> GetManifestById(Guid id, string terminalCode);
        Task<Response<IEnumerable<ThroughTransportResponseDto>>> GetThroughTransports(PmoDateRangeWithPagingDto dto);
        Task<Response<IEnumerable<TallyQuantityVarianceResponseDto>>> GetTallyQuantityVariances(TallyQuantityVarianceQueryRequestDto dto);
        Task<Response<bool>> ConfirmTallyQuantityVariance(TallyQuantityVarianceConfirmationRequestDto dto);
        Task<Response<bool>> SendDeliveryReturn(DeliveryReturnRequestDto dto);
        Task<Response<ContainerAllocationsResponseDto>> GetContainerAllocations(ContainerAllocationsQueryRequestDto dto);
        Task<Response<bool>> SendVoyageDischargingCompletion(VoyageDischargingCompletionRequestDto dto);
        Task<Response<bool>> SendVoyageLoadingCompletion(VoyageLoadingCompletionRequestDto dto);
        Task<Response<Guid>> SendStoreReceiptRevision(StoreReceiptRevisionRequestDto dto);
        Task<Response<Guid>> SendStoreReceiptDimensionsRevision(StoreReceiptDimensionsRevisionRequestDto dto);
        Task<Response<Guid>> SendThroughTransportDelivery(ThroughTransportDeliveryRequestDto dto);
        Task<Response<Guid>> SendVesselLoading(VesselLoadingRequestDto dto);
        Task<Response<Guid>> SendTallySubmission(TallySubmissionRequestDto dto);
        Task<Response<DeliveryResponseDto>> SendDelivery(DeliveryRequestDto dto);
        Task<Response<Guid>> SendVesselDischargeRevision(VesselDischargeRevisionRequestDto dto);
        Task<Response<Guid>> SendVesselDischarge(VesselDischargeRequestDto dto);
        Task<Response<IEnumerable<VesselLoadingPermitResponseDto>>> GetVesselLoadingPermits(PmoDateRangeWithInboxDto dto);
        Task<Response<IEnumerable<LoadingPermitResponseDto>>> GetLoadingPermits(PmoDateRangeWithPagingDto dto);
        Task<Response<bool>> ConfirmLoadingPermit(LoadingPermitConfirmationRequestDto dto);
        Task<Response<bool>> ConfirmVesselLoadingPermit(VesselLoadingPermitConfirmationRequestDto dto);
        Task<Response<IEnumerable<VesselLoadingListResponseDto>>> GetVesselLoadingLists(PmoDateRangeDto dto);

    }
}
