using AutoMapper;
using ExternalIntegration.Service.Application.Abstractions;
using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Client;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Responses;
using ExternalIntegration.Service.Sync.DTOs;
using Microsoft.AspNetCore.Mvc;


namespace ExternalIntegration.Service.Sync.PMO
{
    public class PmoSyncService : IPmoSyncService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPmoClient _client;
        private readonly IMapper _mapper;
        private readonly IGoodwayBillRepository _goodwayBillRepository;
        private readonly IDischargePermitRepository _dischargePermitRepository;
        private readonly IIssueRequestRepository _issueRequestRepository;
        private readonly IVoyageRepository _voyageRepository;
        private readonly IStoreReceiptRepository _storeReceiptRepository;
        private readonly IManifestRepository _manifestRepository;
        private readonly IManifestChangeRepository _manifestChangeRepository;
        private readonly IVesselLoadingPermitRepository _vesselLoadingPermitRepository;
        private readonly IRepository<VesselLoadingList> _vesselLoadingListRepository;
        private readonly ILoadingPermitRepository _loadingPermitRepository;
        private readonly ITallyQuantityVarianceRepository _tallyQuantityVarianceRepository;
        private readonly IThroughTransportRepository _throughTransportRepository;
        private readonly IChangeOwnerRequestRepository _changeOwnerRequestRepository;
        private readonly IConsolidateRequestRepository _consolidateRequestRepository;
        private readonly ISplitRequestRepository _splitRequestRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PmoSyncService(IHttpContextAccessor httpContextAccessor, IPmoClient client
            , IMapper mapper
            , IUnitOfWork unitOfWork
            , IGoodwayBillRepository goodwayBillRepository
            , IDischargePermitRepository dischargePermitRepository
            , IIssueRequestRepository issueRequestRepository
            , IVoyageRepository voyageRepository
            , IStoreReceiptRepository storeReceiptRepository
            , IManifestRepository manifestRepository
            , IManifestChangeRepository manifestChangeRepository
            , IVesselLoadingPermitRepository vesselLoadingPermitRepository
            , IRepository<VesselLoadingList> vesselLoadingListRepository
            , ITallyQuantityVarianceRepository tallyQuantityVarianceRepository
            , IThroughTransportRepository throughTransportRepository
            , IChangeOwnerRequestRepository changeOwnerRequestRepository
            , IConsolidateRequestRepository consolidateRequestRepository
            , ISplitRequestRepository splitRequestRepository
            , ILoadingPermitRepository loadingPermitRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _client = client;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _goodwayBillRepository = goodwayBillRepository;
            _dischargePermitRepository = dischargePermitRepository;
            _issueRequestRepository = issueRequestRepository;
            _voyageRepository = voyageRepository;
            _storeReceiptRepository = storeReceiptRepository;
            _manifestRepository = manifestRepository;
            _manifestChangeRepository = manifestChangeRepository;
            _vesselLoadingPermitRepository = vesselLoadingPermitRepository;
            _vesselLoadingListRepository = vesselLoadingListRepository;
            _tallyQuantityVarianceRepository = tallyQuantityVarianceRepository;
            _throughTransportRepository = throughTransportRepository;
            _changeOwnerRequestRepository = changeOwnerRequestRepository;
            _consolidateRequestRepository = consolidateRequestRepository;
            _splitRequestRepository = splitRequestRepository;
            _loadingPermitRepository = loadingPermitRepository;
        }
        public async Task<Response<bool>> ConfirmWarehouseReceiptRequest(WarehouseReceiptRequestConfirmationDto dto)
        {
            var result = await _client.ConfirmWarehouseReceiptRequest(dto);
            if (result.Status != ResponseStatuses.Success || result.Data != true)
                return result;

            var changeOwner = await _changeOwnerRequestRepository.GetByRequestIdAsync(dto.RequestId, dto.TerminalCode);
            var consolidate = await _consolidateRequestRepository.GetByRequestIdAsync(dto.RequestId, dto.TerminalCode);
            var split = await _splitRequestRepository.GetByRequestIdAsync(dto.RequestId, dto.TerminalCode);
            var issue = await _issueRequestRepository.GetByRequestIdAsync(dto.RequestId, dto.TerminalCode);

            if (changeOwner != null)
                await _changeOwnerRequestRepository.UpdateChangeOwnerRequestApprovalAsync(dto.RequestId, dto.TerminalCode, dto.IsApproved.Value);
            else if (consolidate != null)
                await _consolidateRequestRepository.UpdateConsolidateRequestApprovalAsync(dto.RequestId, dto.TerminalCode, dto.IsApproved.Value);
            else if (split != null)
                await _splitRequestRepository.UpdateSplitRequestApprovalAsync(dto.RequestId, dto.TerminalCode, dto.IsApproved.Value);
            else if (issue != null)
                await _issueRequestRepository.UpdateIssueRequestApprovalAsync(dto.RequestId, dto.TerminalCode, dto.IsApproved.Value);

            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(SplitRequestQueryDto dto)
        {
            var result = await _client.GetSplitRequests(dto);
            if (result.Status != ResponseStatuses.Success || result.Data == null)
                return result;

            foreach (var item in result.Data)
                item.TerminalCode = dto.TerminalCode;
            var requests = _mapper.Map<List<SplitRequest>>(result.Data);
            var newRequests = await _splitRequestRepository.FilterUnpersistedAsync(requests, dto.TerminalCode);
            if (newRequests.Count > 0)
            {
                await _splitRequestRepository.InsertBulkAsync(newRequests);
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(ConsolidateRequestQueryDto dto)
        {
            var result = await _client.GetConsolidateRequests(dto);
            if (result.Status != ResponseStatuses.Success || result.Data == null)
                return result;

            foreach (var item in result.Data)
                item.TerminalCode = dto.TerminalCode;
            var requests = _mapper.Map<List<ConsolidateRequest>>(result.Data);
            var newRequests = await _consolidateRequestRepository.FilterUnpersistedAsync(requests, dto.TerminalCode);
            if (newRequests.Count > 0)
            {
                await _consolidateRequestRepository.InsertBulkAsync(newRequests);
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(ChangeOwnerRequestQueryDto dto)
        {
            var result = await _client.GetChangeOwnerRequests(dto);
            if (result.Status != ResponseStatuses.Success || result.Data == null)
                return result;

            foreach (var item in result.Data)
                item.TerminalCode = dto.TerminalCode;
            var requests = _mapper.Map<List<ChangeOwnerRequest>>(result.Data);
            var newRequests = await _changeOwnerRequestRepository.FilterUnpersistedAsync(requests, dto.TerminalCode);
            if (newRequests.Count > 0)
            {
                await _changeOwnerRequestRepository.InsertBulkAsync(newRequests);
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Response<IEnumerable<GoodwayBillDto>>> GetGoodwayBill(DateRangeDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _goodwayBillRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode);

            var clientResult = await _client.GetGoodwayBill(pmoDateDto);

            var syncMappingDto = _mapper.Map<Response<IEnumerable<GoodwayBillDto>>>(clientResult);

            var newData = await _goodwayBillRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<GoodwayBill>>(syncMappingDto.Data),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _goodwayBillRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<CreateStorageAgreementResultDto>> CreateStorageAgreement(CreateStorageAgreementDto dto)
        {

            var syncMappingRequestDto = _mapper.Map<CreateStorageAgreementRequestDto>(dto);
            var clientResult = await _client.CreateStorageAgreement(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<CreateStorageAgreementResultDto>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<StorageAgreementResultDto>> GetStorageAgreement(GetStorageAgreementDto dto)
        {
            var clientResult = await _client.GetStorageAgreement(dto);
            var syncMappingDto = _mapper.Map<Response<StorageAgreementResultDto>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<bool>> DeleteStorageAgreement(DeleteStorageAgreementDto dto)
        {
            var clientResult = await _client.DeleteStorageAgreement(dto);
            return clientResult;
        }
        public async Task<Response<IEnumerable<DischargePermitDto>>> GetDischargePermit(DateRangeDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _dischargePermitRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode);

            var clientResult = await _client.GetDischargePermit(pmoDateDto);

            var syncMappingDto = _mapper.Map<Response<IEnumerable<DischargePermitDto>>>(clientResult);

            var newData = await _dischargePermitRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<DischargePermit>>(syncMappingDto.Data),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _dischargePermitRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }
        public async Task<Response<Guid>> SubmitTruckTerminalDischarge(TruckTerminalDischargeDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<TruckTerminalDischargeRequestDto>(dto);
            var clientResult = await _client.TruckTerminalDischarge(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<Guid>>(clientResult);
            return syncMappingDto;
        }
        public async Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequest(DateRangeDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _issueRequestRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode);

            var clientResult = await _client.GetIssueRequest(pmoDateDto);

            var syncMappingDto = _mapper.Map<Response<IEnumerable<IssueRequestDto>>>(clientResult);

            var newData = await _issueRequestRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<IssueRequest>>(syncMappingDto.Data),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _issueRequestRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<VoyageDto>>> GetVoyages([FromBody] DateRangeWithPagingDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _voyageRepository.GetLastDateAsync();
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeWithPagingDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode,
                dto.PageIndex,
                dto.PageSize);

            var clientResult = await _client.GetVoyages(pmoDateDto);

            var syncMappingDto = _mapper.Map<Response<IEnumerable<VoyageDto>>>(clientResult.Data.Items);

            var newData = await _voyageRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<Voyage>>(clientResult.Data.Items),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _voyageRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<VoyageDto>> GetVoyageByNoticeNo(VoyageByNoticeNoDto dto)
        {

            var syncMappingRequestDto = _mapper.Map<VoyageByNoticeNoRequestDto>(dto);
            var clientResult = await _client.GetVoyageByNoticeNo(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<VoyageDto>>(clientResult);

            var newData = await _voyageRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<Voyage>>(syncMappingDto.Data),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _voyageRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<string>> IssueRequestConfirmation(IssueRequestConfirmationDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<IssueRequestConfirmationRequestDto>(dto);
            var clientResult = await _client.IssueRequestConfirmation(syncMappingRequestDto);
            if (clientResult.Status == ResponseStatuses.Success)
            {
                await _issueRequestRepository.UpdateIssueRequestApprovalAsync(dto.RequestId, dto.IsApproved);
                await _unitOfWork.SaveChangesAsync();
            }

            var syncMappingDto = _mapper.Map<Response<string>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceipts(DateRangeWithPagingDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _storeReceiptRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeWithPagingDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode,
                dto.PageIndex,
                dto.PageSize);

            var clientResult = await _client.GetStoreReceipts(pmoDateDto);
            var syncMappingDto = _mapper.Map<Response<IEnumerable<StoreReceiptDto>>>(clientResult);

            if (syncMappingDto.Status == ResponseStatuses.Error || syncMappingDto.Data == null)
                return syncMappingDto;

            var sourceById = syncMappingDto.Data.GroupBy(x => x.Id)
                .ToDictionary(x => x.Key, x => x.OrderByDescending(item => item.LastRevisedAt).First());
            var storeReceipts = _mapper.Map<List<StoreReceipt>>(sourceById.Values);

            foreach (var storeReceipt in storeReceipts)
            {
                var source = sourceById[storeReceipt.Id];
                storeReceipt.ManifestItemLinks = GetManifestItemIds(source)
                    .Select(billOfLadingId => new StoreReceiptManifestItem
                    {
                        StoreReceiptId = storeReceipt.Id,
                        BillOfLadingId = billOfLadingId
                    })
                    .ToList();
            }

            var newData = await _storeReceiptRepository.FilterUnpersistedAsync(
                entities: storeReceipts,
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _storeReceiptRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        private static IEnumerable<Guid> GetManifestItemIds(StoreReceiptDto storeReceipt)
        {
            return (storeReceipt.GeneralCargoList ?? Enumerable.Empty<StoreReceiptGeneralCargoDto>())
                .Select(item => item.BillOfLadingId)
                .Concat((storeReceipt.BulkList ?? Enumerable.Empty<StoreReceiptBulkDto>())
                    .Select(item => item.BillOfLadingId))
                .Concat((storeReceipt.ContainerList ?? Enumerable.Empty<StoreReceiptContainerDto>())
                    .Select(item => item.BillOfLadingId))
                .Where(id => id.HasValue && id.Value != Guid.Empty)
                .Select(id => id!.Value)
                .Distinct();
        }

        public async Task<Response<bool>> SendStoreReceiptAllocation(SendStoreReceiptAllocationDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<SendStoreReceiptAllocationRequestDto>(dto);
            var clientResult = await _client.SendStoreReceiptAllocation(syncMappingRequestDto);
            return clientResult;
        }

        public async Task<Response<bool>> SendWarehouseReceiptAllocation(WarehouseReceiptAllocationDto dto)
        {
            var request = _mapper.Map<WarehouseReceiptAllocationRequestDto>(dto);
            return await _client.SendWarehouseReceiptAllocation(request);
        }

        public async Task<Response<IEnumerable<ManifestDto>>> GetManifests(DateRangeWithPagingDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _manifestRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeWithPagingDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode,
                dto.PageIndex,
                dto.PageSize);

            var clientResult = await _client.GetManifests(pmoDateDto);
            var syncMappingDto = _mapper.Map<Response<IEnumerable<ManifestDto>>>(clientResult);

            var newData = await _manifestRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<Manifest>>(syncMappingDto.Data),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _manifestRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<ManifestChangeDto>>> GetManifestChanges(DateRangeWithPagingDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _manifestChangeRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeWithPagingDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode,
                dto.PageIndex,
                dto.PageSize);

            var clientResult = await _client.GetManifestChanges(pmoDateDto);
            var syncMappingDto = _mapper.Map<Response<IEnumerable<ManifestChangeDto>>>(clientResult);

            var newData = await _manifestChangeRepository.FilterUnpersistedAsync(
                entities: _mapper.Map<IEnumerable<ManifestChange>>(syncMappingDto.Data),
                idSelector: t => t.Id,
                dbIdSelector: t => t.Id
            );

            await _manifestChangeRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<ManifestDto>> GetManifestById(Guid id, string terminalCode)
        {
            var clientResult = await _client.GetManifestById(id, terminalCode);
            var syncMappingDto = _mapper.Map<Response<ManifestDto>>(clientResult);

            var manifest = await _manifestRepository.GetAsync(id);
            if (manifest == null)
                return Response<ManifestDto>.Error($"Manifest with ID '{id}' was not found.");

            _manifestRepository.Delete(manifest);
            await _manifestRepository.InsertAsync(manifest);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<ThroughTransportDto>>> GetThroughTransports(DateRangeWithPagingDto dto)
        {
            var fromDate = dto.FromDate ?? await _throughTransportRepository.GetLastDateAsync(dto.TerminalCode);
            var request = new PmoDateRangeWithPagingDto(dto.TerminalCode, fromDate,
                dto.ToDate ?? DateTime.Now.AddDays(1), dto.PortCode, dto.PageIndex, dto.PageSize);
            var clientResult = await _client.GetThroughTransports(request);
            var result = _mapper.Map<Response<IEnumerable<ThroughTransportDto>>>(clientResult);
            if (result.Status == ResponseStatuses.Error || result.Data == null)
                return result;

            foreach (var item in result.Data)
                item.TerminalCode = dto.TerminalCode;

            var newData = await _throughTransportRepository.FilterUnpersistedAsync(
                _mapper.Map<IEnumerable<ThroughTransport>>(result.Data).GroupBy(x => x.Id).Select(x => x.First()),
                x => x.Id, x => x.Id);
            await _throughTransportRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Response<IEnumerable<TallyQuantityVarianceDto>>> GetTallyQuantityVariances(TallyQuantityVarianceQueryDto dto)
        {
            var request = _mapper.Map<TallyQuantityVarianceQueryRequestDto>(dto);
            var clientResult = await _client.GetTallyQuantityVariances(request);
            var result = _mapper.Map<Response<IEnumerable<TallyQuantityVarianceDto>>>(clientResult);
            if (result.Status == ResponseStatuses.Error || result.Data == null)
                return result;

            foreach (var item in result.Data)
                item.TerminalCode = dto.TerminalCode;

            var newData = await _tallyQuantityVarianceRepository.FilterUnpersistedAsync(
                _mapper.Map<IEnumerable<TallyQuantityVariance>>(result.Data), x => x.Id, x => x.Id);
            await _tallyQuantityVarianceRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Response<bool>> ConfirmTallyQuantityVariance(TallyQuantityVarianceConfirmationDto dto)
        {
            var request = _mapper.Map<TallyQuantityVarianceConfirmationRequestDto>(dto);
            var response = await _client.ConfirmTallyQuantityVariance(request);
            if (response.Status == ResponseStatuses.Success)
            {
                _tallyQuantityVarianceRepository.UpdateTallyQuantityVarianceApprovedAsync(dto.Id);
                await _unitOfWork.SaveChangesAsync();
            }
            return _mapper.Map<Response<bool>>(response);
        }

        public async Task<Response<bool>> SendDeliveryReturn(DeliveryReturnDto dto)
        {
            var request = _mapper.Map<DeliveryReturnRequestDto>(dto);
            var response = await _client.SendDeliveryReturn(request);
            return _mapper.Map<Response<bool>>(response);
        }

        public async Task<Response<ContainerAllocationsDto>> GetContainerAllocations(ContainerAllocationsQueryDto dto)
        {
            var request = _mapper.Map<ContainerAllocationsQueryRequestDto>(dto);
            var response = await _client.GetContainerAllocations(request);
            return _mapper.Map<Response<ContainerAllocationsDto>>(response);
        }

        public async Task<Response<bool>> SendVoyageDischargingCompletion(VoyageDischargingCompletionDto dto)
        {
            var request = _mapper.Map<VoyageDischargingCompletionRequestDto>(dto);
            var response = await _client.SendVoyageDischargingCompletion(request);
            return _mapper.Map<Response<bool>>(response);
        }

        public async Task<Response<bool>> SendVoyageLoadingCompletion(VoyageLoadingCompletionDto dto)
        {
            var request = _mapper.Map<VoyageLoadingCompletionRequestDto>(dto);
            var response = await _client.SendVoyageLoadingCompletion(request);
            return _mapper.Map<Response<bool>>(response);
        }

        public async Task<Response<Guid>> SendStoreReceiptRevision(StoreReceiptRevisionDto dto)
        {
            var request = _mapper.Map<StoreReceiptRevisionRequestDto>(dto);
            var response = await _client.SendStoreReceiptRevision(request);
            return _mapper.Map<Response<Guid>>(response);
        }

        public async Task<Response<Guid>> SendStoreReceiptDimensionsRevision(StoreReceiptDimensionsRevisionDto dto)
        {
            var request = _mapper.Map<StoreReceiptDimensionsRevisionRequestDto>(dto);
            var response = await _client.SendStoreReceiptDimensionsRevision(request);
            return _mapper.Map<Response<Guid>>(response);
        }

        public async Task<Response<Guid>> SendThroughTransportDelivery(ThroughTransportDeliveryDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<ThroughTransportDeliveryRequestDto>(dto);
            var clientResult = await _client.SendThroughTransportDelivery(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<Guid>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<Guid>> SendVesselLoading(VesselLoadingDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<VesselLoadingRequestDto>(dto);
            var clientResult = await _client.SendVesselLoading(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<Guid>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<Guid>> SendTallySubmission(TallySubmissionDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<TallySubmissionRequestDto>(dto);
            var clientResult = await _client.SendTallySubmission(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<Guid>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<DeliveryResultDto>> SendDelivery(DeliveryDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<DeliveryRequestDto>(dto);
            var clientResult = await _client.SendDelivery(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<DeliveryResultDto>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<Guid>> SendVesselDischargeRevision(VesselDischargeRevisionDto dto)
        {
            var request = _mapper.Map<VesselDischargeRevisionRequestDto>(dto);
            var response = await _client.SendVesselDischargeRevision(request);
            return _mapper.Map<Response<Guid>>(response);
        }

        public async Task<Response<Guid>> SendVesselDischarge(VesselDischargeDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<VesselDischargeRequestDto>(dto);
            var clientResult = await _client.SendVesselDischarge(syncMappingRequestDto);
            var syncMappingDto = _mapper.Map<Response<Guid>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<VesselLoadingPermitDto>>> GetVesselLoadingPermits(DateRangeWithInboxDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _vesselLoadingPermitRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeWithInboxDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode,
                dto.InMyInbox);

            var clientResult = await _client.GetVesselLoadingPermits(pmoDateDto);

            var syncMappingDto = _mapper.Map<Response<IEnumerable<VesselLoadingPermitDto>>>(clientResult);

            if (syncMappingDto?.Data != null)
                foreach (var item in syncMappingDto.Data)
                    item.TerminalCode = pmoDateDto.TerminalCode;

            var newData = await _vesselLoadingPermitRepository.FilterUnpersistedAsync(
                _mapper.Map<IEnumerable<VesselLoadingPermit>>(syncMappingDto!.Data));

            await _vesselLoadingPermitRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<VesselLoadingListDto>>> GetVesselLoadingLists(DateRangeDto dto)
        {
            var now = DateTime.Now;
            var pmoDateDto = new PmoDateRangeDto(
                dto.TerminalCode,
                dto.FromDate ?? now,
                dto.ToDate ?? now.AddDays(1),
                dto.PortCode);

            var clientResult = await _client.GetVesselLoadingLists(pmoDateDto);
            var syncMappingDto = _mapper.Map<Response<IEnumerable<VesselLoadingListDto>>>(clientResult);

            if (syncMappingDto?.Data == null)
                return syncMappingDto;

            var entities = _mapper.Map<List<VesselLoadingList>>(syncMappingDto.Data);
            foreach (var entity in entities)
                entity.TerminalCode = dto.TerminalCode;

            var newData = await _vesselLoadingListRepository.FilterUnpersistedAsync(
                entities,
                entity => entity.Id,
                entity => entity.Id);

            await _vesselLoadingListRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<IEnumerable<LoadingPermitDto>>> GetLoadingPermits(DateRangeWithPagingDto dto)
        {
            DateTime localFromDate = DateTime.Now;
            DateTime localToDate = DateTime.Now;
            if (dto.FromDate == null)
                localFromDate = await _loadingPermitRepository.GetLastDateAsync(dto.TerminalCode);
            if (dto.ToDate == null)
                localToDate = DateTime.Now.AddDays(1);

            var pmoDateDto = new PmoDateRangeWithPagingDto(
                dto.TerminalCode,
                dto.FromDate ?? localFromDate,
                dto.ToDate ?? localToDate,
                dto.PortCode,
                dto.PageIndex,
                dto.PageSize);

            var clientResult = await _client.GetLoadingPermits(pmoDateDto);

            var syncMappingDto = _mapper.Map<Response<IEnumerable<LoadingPermitDto>>>(clientResult);

            if (syncMappingDto?.Data != null)
                foreach (var item in syncMappingDto.Data)
                    item.TerminalCode = pmoDateDto.TerminalCode;

            var newData = await _loadingPermitRepository.FilterUnpersistedAsync(
                _mapper.Map<IEnumerable<LoadingPermit>>(syncMappingDto!.Data));

            await _loadingPermitRepository.InsertBulkAsync(newData);
            await _unitOfWork.SaveChangesAsync();

            return syncMappingDto;
        }

        public async Task<Response<bool>> ConfirmLoadingPermit(LoadingPermitConfirmationDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<LoadingPermitConfirmationRequestDto>(dto);
            var clientResult = await _client.ConfirmLoadingPermit(syncMappingRequestDto);
            if (clientResult.Status != ResponseStatuses.Error)
            {
                _loadingPermitRepository.UpdateLoadingPermitApprovedAsync(dto.PermitId, dto.IsApproved);
                await _unitOfWork.SaveChangesAsync();
            }
            var syncMappingDto = _mapper.Map<Response<bool>>(clientResult);
            return syncMappingDto;
        }

        public async Task<Response<bool>> ConfirmVesselLoadingPermit(VesselLoadingPermitConfirmationDto dto)
        {
            var syncMappingRequestDto = _mapper.Map<VesselLoadingPermitConfirmationRequestDto>(dto);
            var clientResult = await _client.ConfirmVesselLoadingPermit(syncMappingRequestDto);
            if (clientResult.Status != ResponseStatuses.Error)
            {
                _vesselLoadingPermitRepository.UpdateVesselLoadingPermitApprovedAsync(dto.Id, dto.IsApproved);
                await _unitOfWork.SaveChangesAsync();
            }
            var syncMappingDto = _mapper.Map<Response<bool>>(clientResult);
            return syncMappingDto;
        }
    }
}
