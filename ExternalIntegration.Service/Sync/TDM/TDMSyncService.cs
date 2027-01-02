using AutoMapper;
using ExternalIntegration.Service.Application.Abstractions;
using ExternalIntegration.Service.Application.DTOs;
using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Sync.DTOs;

namespace ExternalIntegration.Service.Sync.TDM
{
    public class TDMSyncService : ITDMSyncService
    {
        private readonly IMapper _mapper;
        private readonly IDischargePermitRepository _dischargePermitRepository;
        private readonly IGoodwayBillRepository _goodwayBillRepository;
        private readonly IIssueRequestRepository _issueRequestRepository;
        private readonly IVoyageRepository _voyageRepository;
        private readonly IStoreReceiptRepository _storeReceiptRepository;
        private readonly IManifestRepository _manifestRepository;
        private readonly IManifestChangeRepository _manifestChangeRepository;
        private readonly IVesselLoadingPermitRepository _vesselLoadingPermitRepository;
        private readonly IVesselLoadingListRepository _vesselLoadingListRepository;
        private readonly ILoadingPermitRepository _loadingPermitRepository;
        private readonly ITallyQuantityVarianceRepository _tallyQuantityVarianceRepository;
        private readonly IThroughTransportRepository _throughTransportRepository;
        private readonly IChangeOwnerRequestRepository _changeOwnerRequestRepository;
        private readonly IConsolidateRequestRepository _consolidateRequestRepository;
        private readonly ISplitRequestRepository _splitRequestRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TDMSyncService(IMapper mapper, IUnitOfWork unitOfWork,
            IDischargePermitRepository dischargePermitRepository
           , IGoodwayBillRepository goodwayBillRepository
           , IIssueRequestRepository issueRequestRepository,
            IVoyageRepository voyageRepository
           , IStoreReceiptRepository storerReceiptRepository
            , IManifestRepository manifestRepository
            , IManifestChangeRepository manifestChangeRepository
            , IVesselLoadingPermitRepository vesselLoadingPermitRepository
            , ILoadingPermitRepository loadingPermitRepository
            , ITallyQuantityVarianceRepository tallyQuantityVarianceRepository
            , IVesselLoadingListRepository vesselLoadingListRepository
            , IChangeOwnerRequestRepository changeOwnerRequestRepository
            , IConsolidateRequestRepository consolidateRequestRepository
            , ISplitRequestRepository splitRequestRepository
            , IThroughTransportRepository throughTransportRepository)
        {
            _changeOwnerRequestRepository = changeOwnerRequestRepository;
            _consolidateRequestRepository = consolidateRequestRepository;
            _splitRequestRepository = splitRequestRepository;
            _throughTransportRepository = throughTransportRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dischargePermitRepository = dischargePermitRepository;
            _goodwayBillRepository = goodwayBillRepository;
            _issueRequestRepository = issueRequestRepository;
            _voyageRepository = voyageRepository;
            _storeReceiptRepository = storerReceiptRepository;
            _manifestRepository = manifestRepository;
            _manifestChangeRepository = manifestChangeRepository;
            _vesselLoadingPermitRepository = vesselLoadingPermitRepository;
            _loadingPermitRepository = loadingPermitRepository;
            _tallyQuantityVarianceRepository = tallyQuantityVarianceRepository;
            _vesselLoadingListRepository = vesselLoadingListRepository;
        }
        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptsByRequestId(
            Guid requestId, string terminalCode, CancellationToken cancellationToken = default)
        {
            var receipts = await _storeReceiptRepository.GetByRequestIdAsync(requestId, terminalCode, cancellationToken);
            return Response<IEnumerable<StoreReceiptDto>>.Success(_mapper.Map<IEnumerable<StoreReceiptDto>>(receipts));
        }

        public async Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default)
        {
            var result = await _splitRequestRepository.GetByTerminalCodeAsync(terminalCode, isApproved, cancellationToken);
            return Response<IEnumerable<SplitRequestDto>>.Success(_mapper.Map<IEnumerable<SplitRequestDto>>(result));
        }

        public async Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default)
        {
            var result = await _consolidateRequestRepository.GetByTerminalCodeAsync(terminalCode, isApproved, cancellationToken);
            return Response<IEnumerable<ConsolidateRequestDto>>.Success(_mapper.Map<IEnumerable<ConsolidateRequestDto>>(result));
        }

        public async Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default)
        {
            var result = await _changeOwnerRequestRepository.GetByTerminalCodeAsync(terminalCode, isApproved, cancellationToken);
            return Response<IEnumerable<ChangeOwnerRequestDto>>.Success(_mapper.Map<IEnumerable<ChangeOwnerRequestDto>>(result));
        }

        public async Task<Response<IEnumerable<GoodwayBillDto>>> GetGoodwayBillByStorageAgreementId(Guid storageAgreementId, string terminalCode)
        {
            var goodwayBills = await _goodwayBillRepository.GetByStorageAgreementIdAsync(storageAgreementId, terminalCode);

            if (goodwayBills == null)
                return Response<IEnumerable<GoodwayBillDto>>.Error("No data found");
            return Response<IEnumerable<GoodwayBillDto>>.Success(_mapper.Map<IEnumerable<GoodwayBillDto>>(goodwayBills));
        }
        public async Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequest(string storageAgreementNo)
        {
            var result = await _issueRequestRepository.GetByStorageAgreementNoAsync(storageAgreementNo);

            if (result == null)
                return Response<IEnumerable<IssueRequestDto>>.Error("No data found");

            return Response<IEnumerable<IssueRequestDto>>.Success(_mapper.Map<IEnumerable<IssueRequestDto>>(result));
        }

        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptByStorageAgreementNo(string storageAgreementNo)
        {
            var result = await _storeReceiptRepository.GetByStorageAgreementNoAsync(storageAgreementNo);

            if (result == null)
                return Response<IEnumerable<StoreReceiptDto>>.Error("No data found");

            return Response<IEnumerable<StoreReceiptDto>>.Success(_mapper.Map<IEnumerable<StoreReceiptDto>>(result));

        }

        public async Task<Response<IEnumerable<StoreReceiptDto>>> GetStoreReceiptByBillOfLadingId(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default)
        {
            var result = await _storeReceiptRepository.GetStoreReceiptByBillOfLadingIdAsync(
                billOfLadingId,
                cancellationToken);

            if (result.Count == 0)
                return Response<IEnumerable<StoreReceiptDto>>.Error("No data found");

            return Response<IEnumerable<StoreReceiptDto>>.Success(
                _mapper.Map<IEnumerable<StoreReceiptDto>>(result));
        }

        public async Task<Response<StoreReceiptDto>> GetStoreReceiptByNo(string no)
        {
            var result = await _storeReceiptRepository.GetByNoAsync(no);

            if (result == null)
                return Response<StoreReceiptDto>.Error("No data found");

            return Response<StoreReceiptDto>.Success(_mapper.Map<StoreReceiptDto>(result));

        }

        public async Task<Response<IEnumerable<TallyQuantityVarianceDto>>> GetTallyQuantityVariance(
            Guid voyageId,
            CancellationToken cancellationToken = default)
        {
            var result = await _tallyQuantityVarianceRepository.GetByVoyageIdAsync(
                voyageId, cancellationToken);

            if (result.Count == 0)
                return Response<IEnumerable<TallyQuantityVarianceDto>>.Error("No data found");

            return Response<IEnumerable<TallyQuantityVarianceDto>>.Success(
                _mapper.Map<IEnumerable<TallyQuantityVarianceDto>>(result));
        }

        public async Task<Response<VesselLoadingPermitResultDto>> GetVesselLoadingPermitRequest(Guid warehouseReceiptId)
        {
            var result = await _vesselLoadingPermitRepository.GetByWarehouseReceiptIdAsync(warehouseReceiptId);

            if (result == null)
                return Response<VesselLoadingPermitResultDto>.Error("No data found");

            return Response<VesselLoadingPermitResultDto>.Success(
                _mapper.Map<VesselLoadingPermitResultDto>(result));
        }

        public async Task<Response<LoadingPermitDto>> GetLoadingPermitRequest(Guid warehouseReceiptId)
        {
            var result = await _loadingPermitRepository.GetByWarehouseReceiptIdAsync(
                warehouseReceiptId);

            if (result == null)
                return Response<LoadingPermitDto>.Error("No data found");

            return Response<LoadingPermitDto>.Success(_mapper.Map<LoadingPermitDto>(result));
        }

        public async Task<Response<IEnumerable<VesselLoadingPermitDto>>> GetApprovedVesselLoadingPermits(Guid warehouseReceiptId)
        {
            var permits = await _vesselLoadingPermitRepository.GetApprovedByWarehouseReceiptIdAsync(warehouseReceiptId);
            return Response<IEnumerable<VesselLoadingPermitDto>>.Success(
                _mapper.Map<IEnumerable<VesselLoadingPermitDto>>(permits));
        }

        public async Task<Response<IEnumerable<LoadingPermitDto>>> GetApprovedLoadingPermits(Guid warehouseReceiptId)
        {
            var permits = await _loadingPermitRepository.GetApprovedByWarehouseReceiptIdAsync(warehouseReceiptId);
            return Response<IEnumerable<LoadingPermitDto>>.Success(
                _mapper.Map<IEnumerable<LoadingPermitDto>>(permits));
        }

        public async Task<Response<VesselLoadingListDto>> GetVesselLoadingListByPermitId(
            Guid permitId,
            CancellationToken cancellationToken = default)
        {
            var loadingList = await _vesselLoadingListRepository.GetByPermitIdAsync(
                permitId,
                cancellationToken);

            if (loadingList == null)
                return Response<VesselLoadingListDto>.Error($"Vessel loading list for permit '{permitId}' was not found.");

            return Response<VesselLoadingListDto>.Success(_mapper.Map<VesselLoadingListDto>(loadingList));
        }

        public async Task<Response<DateTime>> GetDischargePermitsLastDate(string terminalCode)
        {
            var lastDate = await _dischargePermitRepository.GetLastDateAsync(terminalCode);
            if (lastDate.Equals(DateTime.MinValue))
                return Response<DateTime>.Error("No data found");
            return Response<DateTime>.Success(lastDate);
        }

        public async Task<Response<DateTime>> GetGoodwayBillsLastDate(string terminalCode)
        {
            var lastDate = await _goodwayBillRepository.GetLastDateAsync(terminalCode);
            if (lastDate.Equals(DateTime.MinValue))
                return Response<DateTime>.Error("No data found");
            return Response<DateTime>.Success(lastDate);
        }

        public async Task<Response<DateTime>> GetIssueRequestsLastDate(string terminalCode)
        {
            var lastDate = await _issueRequestRepository.GetLastDateAsync(terminalCode);
            if (lastDate.Equals(DateTime.MinValue))
                return Response<DateTime>.Error("No data found");
            return Response<DateTime>.Success(lastDate);
        }

        public async Task<Response<IEnumerable<VoyageDto>>> GetVoyagesFromDate(
            DateTime lastDate,
            CancellationToken cancellationToken = default)
        {
            var voyages = await _voyageRepository.GetFromDateAsync(lastDate, cancellationToken);
            return Response<IEnumerable<VoyageDto>>.Success(_mapper.Map<IEnumerable<VoyageDto>>(voyages));
        }

        public async Task<Response<DateTime>> GetVoyagesLastDate()
        {
            var lastDate = await _voyageRepository.GetLastDateAsync();
            if (lastDate.Equals(DateTime.MinValue))
                return Response<DateTime>.Error("No data found");
            return Response<DateTime>.Success(lastDate);
        }

        public async Task<Response<DateTime>> GetStoreReceiptsLastDate(string terminalCode)
        {
            var lastDate = await _storeReceiptRepository.GetLastDateAsync(terminalCode);
            if (lastDate.Equals(DateTime.MinValue))
                return Response<DateTime>.Error("No data found");
            return Response<DateTime>.Success(lastDate);
        }
        public async Task<Response<IssueRequestDto>> GetIssueRequestByRequestId(Guid requestId, CancellationToken cancellationToken = default)
        {
            var issueRequest = await _issueRequestRepository.GetByRequestIdAsync(requestId, cancellationToken);
            if (issueRequest == null)
                return Response<IssueRequestDto>.Error("Issue request not found.");

            return Response<IssueRequestDto>.Success(_mapper.Map<IssueRequestDto>(issueRequest));
        }

        public async Task<Response<IEnumerable<IssueRequestDto>>> GetIssueRequestById(Guid id)
        {
            var result = await _issueRequestRepository.GetByIdNoAsync(id);

            if (result == null)
                return Response<IEnumerable<IssueRequestDto>>.Error("Not Found");

            return Response<IEnumerable<IssueRequestDto>>.Success(_mapper.Map<IEnumerable<IssueRequestDto>>(result));
        }

        public async Task<Response<IEnumerable<ManifestNoticeToApproveDto>>> GetManifestsNoticeNoToApprove(string terminalCode, string? search)
        {
            var manifestsToApprove = await _manifestRepository.GetManifestsNoticeNoToApprove(terminalCode, search);
            return Response<IEnumerable<ManifestNoticeToApproveDto>>.Success(
                manifestsToApprove ?? Enumerable.Empty<ManifestNoticeToApproveDto>());
        }

        public async Task<Response<IEnumerable<ThroughTransportDto>>> GetThroughTransportAgreementNumbers(
            string terminalCode, string? search, CancellationToken cancellationToken = default)
        {
            var numbers = await _throughTransportRepository.GetNumbersAsync(terminalCode, search, cancellationToken);
            return Response<IEnumerable<ThroughTransportDto>>.Success(_mapper.Map<IEnumerable<ThroughTransportDto>>(numbers));
        }

        public async Task<Response<ThroughTransportDto>> GetThroughTransportById(Guid id, CancellationToken cancellationToken = default)
        {
            var agreement = await _throughTransportRepository.GetByIdAsync(id, cancellationToken);

            if (agreement == null)
                return Response<ThroughTransportDto>.Error($"Through transport '{id}' was not found.");

            var agreementDto = _mapper.Map<ThroughTransportDto>(agreement);
            return Response<ThroughTransportDto>.Success(agreementDto);
        }

        public async Task<Response<ManifestDto>> GetManifestByVoyage(
            string terminalCode, string noticeNo, string voyageNo, CancellationToken cancellationToken = default)
        {
            terminalCode = terminalCode.Trim();
            noticeNo = noticeNo.Trim();
            voyageNo = voyageNo.Trim();

            var manifest = await _manifestRepository.GetByVoyageAsync(terminalCode, noticeNo, voyageNo, cancellationToken);

            if (manifest == null)
                return Response<ManifestDto>.Error($"Manifest for notice '{noticeNo}' and voyage '{voyageNo}' was not found.");

            var manifestDto = _mapper.Map<ManifestDto>(manifest);
            return Response<ManifestDto>.Success(manifestDto);
        }

        public async Task<Response<ManifestDto>> GetManifestById(Guid id)
        {
            var manifest = await _manifestRepository.GetManifestById(id);
            if(manifest == null)
                return Response<ManifestDto>.Error($"Manifest with ID '{id}' was not found.");

            return Response<ManifestDto>.Success(_mapper.Map<ManifestDto>(manifest));

        }

        public async Task<Response<bool>> ApproveManifestAsync(Guid id)
        {
            var result = await _manifestRepository.ApproveManifestAsync(id);
            if(!result)
                return Response<bool>.Error("Manifest not found");

            await _unitOfWork.SaveChangesAsync();

            return Response<bool>.Success(result);          
        }

        public async Task<Response<IEnumerable<ManifestChangeDto>>> GetManifestChangesByTerminalCode(string terminalCode)
        {
            var manifestChanges = await _manifestChangeRepository.GetByTerminalCode(terminalCode);
            if (manifestChanges == null)
                return Response<IEnumerable<ManifestChangeDto>>.Error($"Manifest changes with terminal code '{terminalCode}' was not found.");

            return Response<IEnumerable<ManifestChangeDto>>.Success(_mapper.Map<IEnumerable<ManifestChangeDto>>(manifestChanges));
        }
    }
}
