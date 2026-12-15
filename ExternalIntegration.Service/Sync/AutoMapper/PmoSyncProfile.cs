using AutoMapper;
using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Responses;
using ExternalIntegration.Service.Sync.DTOs;
using Newtonsoft.Json;

namespace ExternalIntegration.Service.Sync.AutoMapper
{
    public class PmoSyncProfile : Profile
    {
        public PmoSyncProfile()
        {
            CreateMap(typeof(Response<>), typeof(Response<>));

            CreateMap<GoodwayBillDto, GoodwayBillResponseDto>()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
                .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => src.CargoList))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList));

            CreateMap<GoodwayBillResponseDto, GoodwayBillDto>()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
                .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => src.CargoList))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList));

            CreateMap<GeneralCargoResponseDto, GeneralCargoDto>();
            CreateMap<BulkResponseDto, BulkDto>();
            CreateMap<ContainerResponseDto, ContainerDto>()
                .ForMember(dest => dest.Goods, opt => opt.MapFrom(src => src.Goods));

            CreateMap<ContainersGoodResponseDto, ContainerGoodDto>();

            CreateMap<CreateStorageAgreementDto, CreateStorageAgreementRequestDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => src.Owner))
                .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => src.OwnerRep));

            CreateMap<OwnerRequestDto, OwnerDto>();
            CreateMap<OwnerDto, OwnerRequestDto>();

            CreateMap<OwnerRepRequestDto, OwnerRepDto>();
            CreateMap<OwnerRepDto, OwnerRepRequestDto>();

            CreateMap<CreateStorageAgreementRequestDto, CreateStorageAgreementDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => src.Owner))
                .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => src.OwnerRep));

            CreateMap<CreateStorageAgreementDto, CreateStorageAgreementRequestDto>();

            CreateMap<CreateStorageAgreementResultDto, CreateStorageAgreementResponseDto>();
            CreateMap<CreateStorageAgreementResponseDto, CreateStorageAgreementResultDto>();

            CreateMap<StorageAgreementResponseDto, StorageAgreementResultDto>()
               .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
               .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => src.CargoList))
               .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList));

            CreateMap<GeneralCargoResponseDto, GeneralCargoResultDto>();
            CreateMap<ContainerResponseDto, ContainerResultDto>();
            CreateMap<ContainersGoodResponseDto, ContainerGoodResultDto>();
            CreateMap<BulkResponseDto, BulkResultDto>();

            CreateMap<DischargePermitDto, DischargePermitResponseDto>();

            CreateMap<TruckTerminalDischargeDto, TruckTerminalDischargeRequestDto>().ReverseMap();
            CreateMap<GeneralCargoTruckTerminalDischargeDto, GeneralCargoTruckTerminalDischargeRequestDto>().ReverseMap();
            CreateMap<BulkTruckTerminalDischargeDto, BulkTruckTerminalDischargeRequestDto>().ReverseMap();
            CreateMap<ContainerTruckTerminalDischargeDto, ContainerTruckTerminalDischargeRequestDto>().ReverseMap();
            CreateMap<DangerousSpecificationDto, DangerousSpecificationRequestDto>().ReverseMap();

            CreateMap<IssueRequestDto, IssueRequestResponseDto>()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
                .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => src.GeneralCargoList))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList))
                .ReverseMap()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
                .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => src.GeneralCargoList))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList));

            CreateMap<IssueRequestGeneralCargoDto, IssueRequestGeneralCargoResponseDto>().ReverseMap();
            CreateMap<IssueRequestBulkDto, IssueRequestBulkResponseDto>().ReverseMap();
            CreateMap<IssueRequestContainerDto, IssueRequestContainerResponseDto>()
            .ForMember(dest => dest.Goods, opt => opt.MapFrom(src => src.Goods))
            .ReverseMap()
            .ForMember(dest => dest.Goods, opt => opt.MapFrom(src => src.Goods));
            CreateMap<IssueRequestContainerGoodDto, IssueRequestContainerGoodResponseDto>().ReverseMap();
            CreateMap<DangerousSpecificationDto, DangerousSpecificationRequestDto>().ReverseMap();

            CreateMap<VoyageDto, Voyage>()
                      .ForMember(dest => dest.VesselData, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.VesselData)));

            CreateMap<IssueRequestConfirmationDto, IssueRequestConfirmationRequestDto>();
            CreateMap<StoreReceiptDto, StoreReceiptResponseDto>()
               .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
               .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => src.GeneralCargoList))
               .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList));

            CreateMap<StoreReceiptResponseDto, StoreReceiptDto>()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => src.BulkList))
                .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => src.GeneralCargoList))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => src.ContainerList));

            CreateMap<StoreReceiptGeneralCargoDto, StoreReceiptGeneralCargoResponseDto>().ReverseMap();
            CreateMap<StoreReceiptBulkDto, StoreReceiptBulkResponseDto>().ReverseMap();
            CreateMap<StoreReceiptContainerDto, StoreReceiptContainerResponseDto>()
            .ForMember(dest => dest.billOfLadingId, opt => opt.MapFrom(src => src.BillOfLadingId))
            .ForMember(dest => dest.Goods, opt => opt.MapFrom(src => src.Goods))
            .ReverseMap()
            .ForMember(dest => dest.BillOfLadingId, opt => opt.MapFrom(src => src.billOfLadingId))
            .ForMember(dest => dest.Goods, opt => opt.MapFrom(src => src.Goods));
            CreateMap<StoreReceiptContainerGoodDto, StoreReceiptContainerGoodResponseDto>()
                .ReverseMap()
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.GrossWeight));
            CreateMap<DangerousSpecificationDto, DangerousSpecificationResponseDto>().ReverseMap();


            CreateMap<SendStoreReceiptAllocationDto, SendStoreReceiptAllocationRequestDto>();

            CreateMap<WarehouseReceiptAllocationDto, WarehouseReceiptAllocationRequestDto>();
            CreateMap<WarehouseReceiptAllocationGeneralCargoDto, WarehouseReceiptAllocationGeneralCargoRequestDto>();
            CreateMap<WarehouseReceiptAllocationCargoDetailsDto, WarehouseReceiptAllocationCargoDetailsRequestDto>();
            CreateMap<WarehouseReceiptAllocationBulkDto, WarehouseReceiptAllocationBulkRequestDto>();
            CreateMap<WarehouseReceiptAllocationBulkDetailsDto, WarehouseReceiptAllocationBulkDetailsRequestDto>();
            CreateMap<WarehouseReceiptAllocationContainerDto, WarehouseReceiptAllocationContainerRequestDto>();

            CreateMap<ManifestResponseDto, ManifestDto>();
            CreateMap<ManifestVoyageResponseDto, ManifestVoyageDto>();
            CreateMap<ManifestVoyageVesselDataResponseDto, ManifestVoyageVesselDataDto>();
            CreateMap<ManifestItemResponseDto, ManifestItemDto>();
            CreateMap<ManifestCompanyResponseDto, ManifestCompanyDto>();
            CreateMap<ManifestGeneralCargoResponseDto, ManifestGeneralCargoDto>();
            CreateMap<ManifestBulkResponseDto, ManifestBulkDto>();
            CreateMap<ManifestContainerResponseDto, ManifestContainerDto>();
            CreateMap<ManifestContainerGoodResponseDto, ManifestContainerGoodDto>();

            CreateMap<ManifestChangeResponseDto, ManifestChangeDto>();
            CreateMap<ManifestChangeLogResponseDto, ManifestChangeLogDto>();

            CreateMap<ThroughTransportResponseDto, ThroughTransportDto>()
                .ForMember(dest => dest.TerminalCode, opt => opt.Ignore());
            CreateMap<ThroughTransportBulkResponseDto, ThroughTransportBulkDto>();
            CreateMap<ThroughTransportCargoResponseDto, ThroughTransportCargoDto>();
            CreateMap<ThroughTransportContainerResponseDto, ThroughTransportContainerDto>();
            CreateMap<ThroughTransportGoodResponseDto, ThroughTransportGoodDto>();

            CreateMap<TallyQuantityVarianceResponseDto, TallyQuantityVarianceDto>()
                .ForMember(dest => dest.IsApproved, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedAt, opt => opt.Ignore())
                .ForMember(dest => dest.TerminalCode, opt => opt.Ignore());
            CreateMap<TallyQuantityVarianceBillOfLadingResponseDto, TallyQuantityVarianceBillOfLadingDto>();
            CreateMap<TallyQuantityVarianceContainerResponseDto, TallyQuantityVarianceContainerDto>();
            CreateMap<TallyQuantityVarianceGeneralCargoResponseDto, TallyQuantityVarianceGeneralCargoDto>();
            CreateMap<TallyQuantityVarianceBulkResponseDto, TallyQuantityVarianceBulkDto>();
            CreateMap<TallyQuantityVarianceApproverResponseDto, TallyQuantityVarianceApproverDto>();
            CreateMap<TallyQuantityVarianceQueryDto, TallyQuantityVarianceQueryRequestDto>();
            CreateMap<TallyQuantityVarianceConfirmationDto, TallyQuantityVarianceConfirmationRequestDto>();
            CreateMap<ContainerAllocationsQueryDto, ContainerAllocationsQueryRequestDto>();
            CreateMap<ContainerAllocationsResponseDto, ContainerAllocationsDto>();
            CreateMap<ContainerAllocationResponseDto, ContainerAllocationDto>();
            CreateMap<GeneralCargoDeliveryReturnDto, GeneralCargoDeliveryReturnRequestDto>();
            CreateMap<BulkDeliveryReturnDto, BulkDeliveryReturnRequestDto>();
            CreateMap<DangerousSpecificationDeliveryReturnDto, DangerousSpecificationDeliveryReturnRequestDto>();
            CreateMap<DeliveryReturnDto, DeliveryReturnRequestDto>();

            CreateMap<VoyageDischargingCompletionDto, VoyageDischargingCompletionRequestDto>();
            CreateMap<VoyageLoadingCompletionDto, VoyageLoadingCompletionRequestDto>();

            CreateMap<StoreReceiptRevisionDto, StoreReceiptRevisionRequestDto>();
            CreateMap<StoreReceiptRevisionContainerDto, StoreReceiptRevisionContainerRequestDto>();
            CreateMap<StoreReceiptRevisionCargoDto, StoreReceiptRevisionCargoRequestDto>();
            CreateMap<StoreReceiptRevisionGoodDto, StoreReceiptRevisionGoodRequestDto>();
            CreateMap<StoreReceiptRevisionSourceDto, StoreReceiptRevisionSourceRequestDto>();
            CreateMap<StoreReceiptRevisionBulkDto, StoreReceiptRevisionBulkRequestDto>();
            CreateMap<StoreReceiptRevisionBulkGoodDto, StoreReceiptRevisionBulkGoodRequestDto>();
            CreateMap<StoreReceiptRevisionBulkSourceDto, StoreReceiptRevisionBulkSourceRequestDto>();
            CreateMap<StoreReceiptRevisionDangerousSpecificationDto, StoreReceiptRevisionDangerousSpecificationRequestDto>();
            CreateMap<StoreReceiptDimensionsRevisionDto, StoreReceiptDimensionsRevisionRequestDto>();
            CreateMap<StoreReceiptDimensionsRevisionGoodDto, StoreReceiptDimensionsRevisionGoodRequestDto>();
            CreateMap<StoreReceiptDimensionsRevisionSourceGoodDto, StoreReceiptDimensionsRevisionSourceGoodRequestDto>();
            CreateMap<StoreReceiptDimensionsRevisionDestinationDto, StoreReceiptDimensionsRevisionDestinationRequestDto>();

            CreateMap<ThroughTransportDeliveryDto, ThroughTransportDeliveryRequestDto>();
            CreateMap<GeneralCargoThroughTransportDeliveryDto, GeneralCargoThroughTransportDeliveryRequestDto>();
            CreateMap<BulkThroughTransportDeliveryDto, BulkThroughTransportDeliveryRequestDto>();
            CreateMap<DangerousSpecificationThroughTransportDeliveryDto, DangerousSpecificationThroughTransportDeliveryRequestDto>();

            CreateMap<VesselLoadingDto, VesselLoadingRequestDto>();
            CreateMap<GeneralCargoVesselLoadingDto, GeneralCargoVesselLoadingRequestDto>();
            CreateMap<BulkVesselLoadingDto, BulkVesselLoadingRequestDto>();
            CreateMap<ContainerVesselLoadingDto, ContainerVesselLoadingRequestDto>();
            CreateMap<VesselLoadingDischargeSpecificationDto, VesselLoadingDischargeSpecificationRequestDto>();

            CreateMap<TallySubmissionDto, TallySubmissionRequestDto>();
            CreateMap<GeneralCargoTallySubmissionDto, GeneralCargoTallySubmissionRequestDto>();
            CreateMap<BulkTallySubmissionDto, BulkTallySubmissionRequestDto>();
            CreateMap<DangerousSpecificationTallySubmissionDto, DangerousSpecificationTallySubmissionRequestDto>();

            CreateMap<DeliveryDto, DeliveryRequestDto>();
            CreateMap<GeneralCargoDeliveryDto, GeneralCargoDeliveryRequestDto>();
            CreateMap<BulkDeliveryDto, BulkDeliveryRequestDto>();
            CreateMap<DangerousSpecificationDeliveryDto, DangerousSpecificationDeliveryRequestDto>();
            CreateMap<DeliveryResponseDto, DeliveryResultDto>();

            CreateMap<VesselDischargeRevisionDto, VesselDischargeRevisionRequestDto>();
            CreateMap<GeneralCargoVesselDischargeRevisionDto, GeneralCargoVesselDischargeRevisionRequestDto>();
            CreateMap<ContainerVesselDischargeRevisionDto, ContainerVesselDischargeRevisionRequestDto>();
            CreateMap<DangerousSpecificationVesselDischargeRevisionDto, DangerousSpecificationVesselDischargeRevisionRequestDto>();
            CreateMap<VesselDischargeRevisionSpecificationDto, VesselDischargeRevisionSpecificationRequestDto>();
            CreateMap<BulkVesselDischargeRevisionDto, BulkVesselDischargeRevisionRequestDto>();
            CreateMap<VesselDischargeDto, VesselDischargeRequestDto>().ReverseMap();
            CreateMap<GeneralCargoVesselDischargeDto, GeneralCargoVesselDischargeRequestDto>().ReverseMap();
            CreateMap<BulkVesselDischargeDto, BulkVesselDischargeRequestDto>().ReverseMap();
            CreateMap<ContainerVesselDischargeDto, ContainerVesselDischargeRequestDto>().ReverseMap();
            CreateMap<DangerousSpecificationVesselDischargeDto, DangerousSpecificationVesselDischargeRequestDto>().ReverseMap();
            CreateMap<VesselDischargeSpecificationDto, VesselDischargeSpecificationRequestDto>().ReverseMap();

            CreateMap<VesselLoadingPermitResponseDto, VesselLoadingPermitDto>();
            CreateMap<VesselLoadingPermitGeneralCargoResponseDto, VesselLoadingPermitGeneralCargoDto>();
            CreateMap<VesselLoadingPermitBulkResponseDto, VesselLoadingPermitBulkDto>();
            CreateMap<VesselLoadingPermitContainerResponseDto, VesselLoadingPermitContainerDto>();
            CreateMap<VesselLoadingPermitDangerousSpecificationResponseDto, VesselLoadingPermitDangerousSpecificationDto>();
            CreateMap<VesselLoadingPermitContainerGoodResponseDto, VesselLoadingPermitContainerGoodDto>();

            CreateMap<VesselLoadingListResponseDto, VesselLoadingListDto>();
            CreateMap<VesselLoadingListVoyageResponseDto, VesselLoadingListVoyageDto>();
            CreateMap<VesselLoadingListVesselDataResponseDto, VesselLoadingListVesselDataDto>();
            CreateMap<VesselLoadingListPermitResponseDto, VesselLoadingListPermitDto>();
            CreateMap<VesselLoadingListBulkResponseDto, VesselLoadingListBulkDto>();
            CreateMap<VesselLoadingListGeneralCargoResponseDto, VesselLoadingListGeneralCargoDto>();
            CreateMap<VesselLoadingListContainerResponseDto, VesselLoadingListContainerDto>();
            CreateMap<VesselLoadingListContainerGoodResponseDto, VesselLoadingListContainerGoodDto>();

            CreateMap<LoadingPermitResponseDto, LoadingPermitDto>();
            CreateMap<LoadingPermitGeneralCargoResponseDto, LoadingPermitGeneralCargoDto>();
            CreateMap<LoadingPermitBulkResponseDto, LoadingPermitBulkDto>();
            CreateMap<LoadingPermitContainerResponseDto, LoadingPermitContainerDto>();
            CreateMap<LoadingPermitDangerousSpecificationResponseDto, LoadingPermitDangerousSpecificationDto>();
            CreateMap<LoadingPermitContainerGoodResponseDto, LoadingPermitContainerGoodDto>();

            CreateMap<LoadingPermitConfirmationDto, LoadingPermitConfirmationRequestDto>();
            CreateMap<VesselLoadingPermitConfirmationDto, VesselLoadingPermitConfirmationRequestDto>();

        }
    }
}
