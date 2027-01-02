using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Sync.DTOs;
using ExternalIntegration.Service.Sync.PMO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIntegration.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PMOController : ControllerBase
    {
        private readonly IPmoSyncService _pmoSyncService;

        public PMOController(IPmoSyncService pmoSyncService)
        {
            _pmoSyncService = pmoSyncService;
        }

        [HttpPost("ConfirmWarehouseReceiptRequest")]
        public async Task<Response<bool>> ConfirmWarehouseReceiptRequest([FromBody] WarehouseReceiptRequestConfirmationDto dto)
        {
            return await _pmoSyncService.ConfirmWarehouseReceiptRequest(dto);
        }

        [HttpGet("GetSplitRequests")]
        public async Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests([FromQuery] SplitRequestQueryDto dto)
        {
            return await _pmoSyncService.GetSplitRequests(dto);
        }

        [HttpGet("GetConsolidateRequests")]
        public async Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests([FromQuery] ConsolidateRequestQueryDto dto)
        {
            return await _pmoSyncService.GetConsolidateRequests(dto);
        }

        [HttpGet("GetChangeOwnerRequests")]
        public async Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests([FromQuery] ChangeOwnerRequestQueryDto dto)
        {
            return await _pmoSyncService.GetChangeOwnerRequests(dto);
        }

        [HttpGet("GetGoodwayBill")]
        public async Task<Response<IEnumerable<GoodwayBillDto>>> GetGoodwayBill([FromQuery] DateRangeDto dto)
        {
            return await _pmoSyncService.GetGoodwayBill(dto);
        }

        [HttpPost("CreateStorageAgreement")]
        public async Task<Response<CreateStorageAgreementResultDto>> CreateStorageAgreement([FromBody] CreateStorageAgreementDto dto)
        {
            return await _pmoSyncService.CreateStorageAgreement(dto);
        }

        [HttpGet("GetStorageAgreement")]
        public async Task<Response<StorageAgreementResultDto>> GetStorageAgreement([FromQuery]  GetStorageAgreementDto dto)
        {
             var result = await _pmoSyncService.GetStorageAgreement(dto);
            return result;
        }
        
        [HttpPost("DeleteStorageAgreement")]
        public async  Task<Response<Boolean>> DeleteStorageAgreement([FromBody] DeleteStorageAgreementDto dto)
        {
            var result = await _pmoSyncService.DeleteStorageAgreement(dto);
            return result;
        }
        [HttpGet("GetDischargePermit")]
        public async Task<Response<IEnumerable<DischargePermitDto>>> GetDischargePermit([FromQuery] DateRangeDto dto)
        {
            return await _pmoSyncService.GetDischargePermit(dto);
        }

        [HttpPost("SubmitTruckTerminalDischarge")]
        public async Task<Response<Guid>> SubmitTruckTerminalDischarge([FromBody] TruckTerminalDischargeDto dto)
        {
            return await _pmoSyncService.SubmitTruckTerminalDischarge(dto);
        }

        [HttpGet("GetIssueRequest")]
        public async Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequest([FromQuery] DateRangeDto dto)
        {
            return await _pmoSyncService.GetIssueRequest(dto);
        }
        [HttpGet("GetVoyages")]
        public async Task<Response<IEnumerable<VoyageDto>>> GetVoyages([FromQuery] DateRangeWithPagingDto dto)
        {
            return await _pmoSyncService.GetVoyages(dto);
        }
        [HttpGet("GetVoyageByNoticeNo")]
        public async Task<Response<VoyageDto>> GetVoyageByNoticeNo([FromQuery] VoyageByNoticeNoDto dto)
        {
            return await _pmoSyncService.GetVoyageByNoticeNo(dto);
        }
        [HttpPost("IssueRequestConfirmation")]
        public async Task<Response<string>> IssueRequestConfirmation([FromBody] IssueRequestConfirmationDto dto)
        {
            return await _pmoSyncService.IssueRequestConfirmation(dto);
        }
        [HttpGet("GetStoreReceipts")]
        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceipts([FromQuery] DateRangeWithPagingDto dto)
        {
            return await _pmoSyncService.GetStoreReceipts(dto);
        }
        [HttpPost("SendStoreReceiptAllocation")]
        public async Task<Response<bool>> SendStoreReceiptAllocation([FromBody] SendStoreReceiptAllocationDto dto)
        {
            return await _pmoSyncService.SendStoreReceiptAllocation(dto);
        }

        [HttpPost("WReceiptsAllocation")]
        public async Task<Response<bool>> SendWarehouseReceiptAllocation([FromBody] WarehouseReceiptAllocationDto dto)
        {
            return await _pmoSyncService.SendWarehouseReceiptAllocation(dto);
        }

        [HttpGet("GetManifests")]
        public async Task<Response<IEnumerable<ManifestDto>>> GetManifests([FromQuery] DateRangeWithPagingDto dto)
        {
            return await _pmoSyncService.GetManifests(dto);
        }

        [HttpGet("GetManifestChanges")]
        public async Task<Response<IEnumerable<ManifestChangeDto>>> GetManifestChanges([FromQuery] DateRangeWithPagingDto dto)
        {
            return await _pmoSyncService.GetManifestChanges(dto);
        }

        [HttpGet("GetThroughTransports")]
        public async Task<Response<IEnumerable<ThroughTransportDto>>> GetThroughTransports([FromQuery] DateRangeWithPagingDto dto)
        {
            return await _pmoSyncService.GetThroughTransports(dto);
        }

        [HttpGet("GetTallyQuantityVariances")]
        public async Task<Response<IEnumerable<TallyQuantityVarianceDto>>> GetTallyQuantityVariances([FromQuery] TallyQuantityVarianceQueryDto dto)
        {
            return await _pmoSyncService.GetTallyQuantityVariances(dto);
        }

        [HttpPost("ConfirmTallyQuantityVariance")]
        public async Task<Response<bool>> ConfirmTallyQuantityVariance([FromBody] TallyQuantityVarianceConfirmationDto dto)
        {
            return await _pmoSyncService.ConfirmTallyQuantityVariance(dto);
        }

        [HttpPost("SendDeliveryReturn")]
        public async Task<Response<bool>> SendDeliveryReturn([FromBody] DeliveryReturnDto dto)
        {
            return await _pmoSyncService.SendDeliveryReturn(dto);
        }

        [HttpGet("GetContainerAllocations")]
        public async Task<Response<ContainerAllocationsDto>> GetContainerAllocations([FromQuery] ContainerAllocationsQueryDto dto)
        {
            return await _pmoSyncService.GetContainerAllocations(dto);
        }

        [HttpPost("SendVoyageDischargingCompletion")]
        public async Task<Response<bool>> SendVoyageDischargingCompletion([FromBody] VoyageDischargingCompletionDto dto)
        {
            return await _pmoSyncService.SendVoyageDischargingCompletion(dto);
        }

        [HttpPost("SendVoyageLoadingCompletion")]
        public async Task<Response<bool>> SendVoyageLoadingCompletion([FromBody] VoyageLoadingCompletionDto dto)
        {
            return await _pmoSyncService.SendVoyageLoadingCompletion(dto);
        }

        [HttpPost("SendStoreReceiptRevision")]
        public async Task<Response<Guid>> SendStoreReceiptRevision([FromBody] StoreReceiptRevisionDto dto)
        {
            return await _pmoSyncService.SendStoreReceiptRevision(dto);
        }

        [HttpPost("SendStoreReceiptDimensionsRevision")]
        public async Task<Response<Guid>> SendStoreReceiptDimensionsRevision([FromBody] StoreReceiptDimensionsRevisionDto dto)
        {
            return await _pmoSyncService.SendStoreReceiptDimensionsRevision(dto);
        }

        [HttpPost("SendThroughTransportDelivery")]
        public async Task<Response<Guid>> SendThroughTransportDelivery([FromBody] ThroughTransportDeliveryDto dto)
        {
            return await _pmoSyncService.SendThroughTransportDelivery(dto);
        }

        [HttpPost("SendVesselLoading")]
        public async Task<Response<Guid>> SendVesselLoading([FromBody] VesselLoadingDto dto)
        {
            return await _pmoSyncService.SendVesselLoading(dto);
        }

        [HttpPost("SendTallySubmission")]
        public async Task<Response<Guid>> SendTallySubmission([FromBody] TallySubmissionDto dto)
        {
            return await _pmoSyncService.SendTallySubmission(dto);
        }

        [HttpPost("SendDelivery")]
        public async Task<Response<DeliveryResultDto>> SendDelivery([FromBody] DeliveryDto dto)
        {
            return await _pmoSyncService.SendDelivery(dto);
        }

        [HttpPost("SendVesselDischargeRevision")]
        public async Task<Response<Guid>> SendVesselDischargeRevision([FromBody] VesselDischargeRevisionDto dto)
        {
            return await _pmoSyncService.SendVesselDischargeRevision(dto);
        }

        [HttpPost("SendVesselDischarge")]
        public async Task<Response<Guid>> SendVesselDischarge([FromBody] VesselDischargeDto dto)
        {
            return await _pmoSyncService.SendVesselDischarge(dto);
        }

        [HttpGet("GetVesselLoadingPermits")]
        public async Task<Response<IEnumerable<VesselLoadingPermitDto>>> GetVesselLoadingPermits([FromQuery] DateRangeWithInboxDto dto)
        {
            return await _pmoSyncService.GetVesselLoadingPermits(dto);
        }

        [HttpGet("GetVesselLoadingLists")]
        public async Task<Response<IEnumerable<VesselLoadingListDto>>> GetVesselLoadingLists([FromQuery] DateRangeDto dto)
        {
            return await _pmoSyncService.GetVesselLoadingLists(dto);
        }

        [HttpGet("GetLoadingPermits")]
        public async Task<Response<IEnumerable<LoadingPermitDto>>> GetLoadingPermits([FromQuery] DateRangeWithPagingDto dto)
        {
            return await _pmoSyncService.GetLoadingPermits(dto);
        }

        [HttpPost("ConfirmLoadingPermit")]
        public async Task<Response<bool>> ConfirmLoadingPermit([FromBody] LoadingPermitConfirmationDto dto)
        {
            return await _pmoSyncService.ConfirmLoadingPermit(dto);
        }

        [HttpPost("ConfirmVesselLoadingPermit")]
        public async Task<Response<bool>> ConfirmVesselLoadingPermit(
            [FromBody] VesselLoadingPermitConfirmationDto dto)
        {
            return await _pmoSyncService.ConfirmVesselLoadingPermit(dto);
        }
    }
}
