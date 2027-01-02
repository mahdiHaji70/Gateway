using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Responses;
using ExternalIntegration.Service.Sync.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIntegration.Service.Sync.PMO
{
    public interface IPmoSyncService
    {
        Task<Response<bool>> ConfirmWarehouseReceiptRequest(WarehouseReceiptRequestConfirmationDto dto);
        Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(SplitRequestQueryDto dto);
        Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(ConsolidateRequestQueryDto dto);
        Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(ChangeOwnerRequestQueryDto dto);
        Task<Response<IEnumerable<GoodwayBillDto>>> GetGoodwayBill(DateRangeDto dto);
        Task<Response<CreateStorageAgreementResultDto>> CreateStorageAgreement(CreateStorageAgreementDto dto);
        Task<Response<StorageAgreementResultDto>> GetStorageAgreement(GetStorageAgreementDto agreementNo);
        Task<Response<Boolean>> DeleteStorageAgreement(DeleteStorageAgreementDto agreementNo);
        Task<Response<IEnumerable<DischargePermitDto>>> GetDischargePermit(DateRangeDto dto);
        Task<Response<Guid>> SubmitTruckTerminalDischarge(TruckTerminalDischargeDto dto);
        Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequest(DateRangeDto dto);
        Task<Response<IEnumerable<VoyageDto>>> GetVoyages(DateRangeWithPagingDto dto);
        Task<Response<VoyageDto>> GetVoyageByNoticeNo(VoyageByNoticeNoDto dto);
        Task<Response<string>> IssueRequestConfirmation(IssueRequestConfirmationDto dto);
        Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceipts(DateRangeWithPagingDto dto);
        Task<Response<bool>> SendStoreReceiptAllocation( SendStoreReceiptAllocationDto dto);
        Task<Response<bool>> SendWarehouseReceiptAllocation(WarehouseReceiptAllocationDto dto);
        Task<Response<IEnumerable<ManifestDto>>> GetManifests(DateRangeWithPagingDto dto);
        Task<Response<IEnumerable<ManifestChangeDto>>> GetManifestChanges(DateRangeWithPagingDto dto);
        Task<Response<ManifestDto>> GetManifestById(Guid id, string terminalCode);
        Task<Response<IEnumerable<ThroughTransportDto>>> GetThroughTransports(DateRangeWithPagingDto dto);
        Task<Response<IEnumerable<TallyQuantityVarianceDto>>> GetTallyQuantityVariances(TallyQuantityVarianceQueryDto dto);
        Task<Response<bool>> ConfirmTallyQuantityVariance(TallyQuantityVarianceConfirmationDto dto);
        Task<Response<bool>> SendDeliveryReturn(DeliveryReturnDto dto);
        Task<Response<ContainerAllocationsDto>> GetContainerAllocations(ContainerAllocationsQueryDto dto);
        Task<Response<bool>> SendVoyageDischargingCompletion(VoyageDischargingCompletionDto dto);
        Task<Response<bool>> SendVoyageLoadingCompletion(VoyageLoadingCompletionDto dto);
        Task<Response<Guid>> SendStoreReceiptRevision(StoreReceiptRevisionDto dto);
        Task<Response<Guid>> SendStoreReceiptDimensionsRevision(StoreReceiptDimensionsRevisionDto dto);
        Task<Response<Guid>> SendThroughTransportDelivery(ThroughTransportDeliveryDto dto);
        Task<Response<Guid>> SendVesselLoading(VesselLoadingDto dto);
        Task<Response<Guid>> SendTallySubmission(TallySubmissionDto dto);
        Task<Response<DeliveryResultDto>> SendDelivery(DeliveryDto dto);
        Task<Response<Guid>> SendVesselDischargeRevision(VesselDischargeRevisionDto dto);
        Task<Response<Guid>> SendVesselDischarge(VesselDischargeDto dto);
        Task<Response<IEnumerable<VesselLoadingPermitDto>>> GetVesselLoadingPermits(DateRangeWithInboxDto dto);        
        Task<Response<IEnumerable<VesselLoadingListDto>>> GetVesselLoadingLists(DateRangeDto dto);
        Task<Response<IEnumerable<LoadingPermitDto>>> GetLoadingPermits(DateRangeWithPagingDto dto);
        Task<Response<bool>> ConfirmLoadingPermit(LoadingPermitConfirmationDto dto);
        Task<Response<bool>> ConfirmVesselLoadingPermit(VesselLoadingPermitConfirmationDto dto);

    }
}
