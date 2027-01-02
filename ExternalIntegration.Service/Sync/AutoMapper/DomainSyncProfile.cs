using AutoMapper;
using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Sync.DTOs;
using Newtonsoft.Json;

namespace ExternalIntegration.Service.Sync.AutoMapper
{
    public class DomainSyncProfile : Profile
    {
        public DomainSyncProfile()
        {
            CreateMap(typeof(Response<>), typeof(Response<>));
            CreateMap<SplitRequest, SplitRequestDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<SplitRequestOwnerDto>(src.Owner!)))
                .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<SplitRequestOwnerRepDto>(src.OwnerRep!)))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<SplitRequestItemDto>>(src.Items!)))
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.Ignore())
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Owner)))
                .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.OwnerRep)))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Items)));

            CreateMap<ConsolidateRequest, ConsolidateRequestDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ConsolidateRequestOwnerDto>>(src.Owner!)))
                .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ConsolidateRequestOwnerRepDto>>(src.OwnerRep!)))
                .ForMember(dest => dest.SourceWarehouseReceipts, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ConsolidateRequestReceiptDto>>(src.SourceWarehouseReceipts!)))
                .ForMember(dest => dest.DestinationWarehouseReceipts, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ConsolidateRequestReceiptDto>>(src.DestinationWarehouseReceipts!)))
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.Ignore())
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Owner)))
                .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.OwnerRep)))
                .ForMember(dest => dest.SourceWarehouseReceipts, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.SourceWarehouseReceipts)))
                .ForMember(dest => dest.DestinationWarehouseReceipts, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.DestinationWarehouseReceipts)));

            CreateMap<ChangeOwnerRequest, ChangeOwnerRequestDto>()
                .ForMember(dest => dest.NewOwner, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ChangeOwnerRequestOwnerDto>>(src.NewOwner!)))
                .ForMember(dest => dest.NewOwnerRep, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ChangeOwnerRequestOwnerRepDto>>(src.NewOwnerRep!)))
                .ForMember(dest => dest.WarehouseReceipts, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ChangeOwnerRequestReceiptDto>>(src.WarehouseReceipts!)))
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.Ignore())
                .ForMember(dest => dest.NewOwner, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.NewOwner)))
                .ForMember(dest => dest.NewOwnerRep, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.NewOwnerRep)))
                .ForMember(dest => dest.WarehouseReceipts, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.WarehouseReceipts)));

            CreateMap<GoodwayBill, GoodwayBillDto>()
               .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<BulkDto>>(src.BulkList)))
               .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<GeneralCargoDto>>(src.CargoList)))
               .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ContainerDto>>(src.ContainerList)))
               .ReverseMap()
               .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BulkList)))
               .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.CargoList)))
               .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ContainerList)));


            CreateMap<DischargePermitDto, DischargePermit>();
            CreateMap(typeof(List<>), typeof(Response<>));

            CreateMap<IssueRequest, IssueRequestDto>()
                     .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<OwnerDto>(src.Owner)))
                     .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<OwnerRepDto>(src.OwnerRep)))
                     .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<IssueRequestBulkDto>>(src.BulkList)))
                     .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<IssueRequestGeneralCargoDto>>(src.GeneralCargoList)))
                     .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<IssueRequestContainerDto>>(src.ContainerList)))
            .ReverseMap()
            .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Owner)))
            .ForMember(dest => dest.OwnerRep, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.OwnerRep)))
            .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BulkList)))
            .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.GeneralCargoList)))
            .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ContainerList)));


            CreateMap<Voyage, VoyageDto>()
            .ForMember(dest => dest.VesselData, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<VoyageVesselDataDto>(src.VesselData)));

            CreateMap<StoreReceipt, StoreReceiptDto>()
             .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<StoreReceiptBulkDto>>(src.BulkList)))
             .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<StoreReceiptGeneralCargoDto>>(src.GeneralCargoList)))
             .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<StoreReceiptContainerDto>>(src.ContainerList)))
             .ReverseMap()
             .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BulkList)))
             .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.GeneralCargoList)))
             .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ContainerList)));


            CreateMap<Manifest, ManifestDto>()
             .ForMember(dest => dest.Voyage, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<ManifestVoyageDto>(src.Voyage)))
             .ForMember(dest => dest.Items, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ManifestItemDto>>(src.Items)))
             .ReverseMap()
             .ForMember(dest => dest.NoticeNo, opt => opt.MapFrom(src => src.Voyage.NoticeNo))
             .ForMember(dest => dest.VoyageNo, opt => opt.MapFrom(src => src.Voyage.VoyageNo))
             .ForMember(dest => dest.Voyage, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Voyage)))
             .ForMember(dest => dest.Items, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Items)));

            CreateMap<string, List<ManifestItemDto>>()
            .ConvertUsing(src => JsonConvert.DeserializeObject<List<ManifestItemDto>>(src)!);

            CreateMap<ManifestChangeDto, ManifestChange>()
             .ForMember(dest => dest.ChangeLogs, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ChangeLogs)))
             .ReverseMap()
             .ForMember(dest => dest.ChangeLogs, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<ManifestChangeLogDto>(src.ChangeLogs)));

            CreateMap<VesselLoadingList, VesselLoadingListDto>()
                .ForMember(dest => dest.Voyage, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<VesselLoadingListVoyageDto>(src.Voyage)))
                .ForMember(dest => dest.Permits, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingListPermitDto>>(src.Permits)))
                .ReverseMap()
                .ForMember(dest => dest.Voyage, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Voyage)))
                .ForMember(dest => dest.Permits, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Permits)));

            CreateMap<VesselLoadingPermit, VesselLoadingPermitDto>()
            .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingPermitBulkDto>>(src.BulkList)))
            .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingPermitGeneralCargoDto>>(src.GeneralCargoList)))
            .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingPermitContainerDto>>(src.ContainerList)))
            .ReverseMap()
            .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BulkList)))
            .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.GeneralCargoList)))
            .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ContainerList)));

            CreateMap<VesselLoadingPermit, VesselLoadingPermitResultDto>()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingPermitBulkDto>>(src.BulkList)))
                .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingPermitGeneralCargoDto>>(src.GeneralCargoList)))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<VesselLoadingPermitContainerDto>>(src.ContainerList)));

            CreateMap<TallyQuantityVariance, TallyQuantityVarianceDto>()
                .ForMember(dest => dest.BillOfLadings, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<TallyQuantityVarianceBillOfLadingDto>>(src.BillOfLadings)))
                .ForMember(dest => dest.Approvers, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<TallyQuantityVarianceApproverDto>>(src.Approvers)))
                .ReverseMap()
                .ForMember(dest => dest.BillOfLadings, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BillOfLadings)))
                .ForMember(dest => dest.Approvers, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Approvers)));

            CreateMap<ThroughTransport, ThroughTransportDto>()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ThroughTransportBulkDto>>(src.BulkList)))
                .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ThroughTransportCargoDto>>(src.CargoList)))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<ThroughTransportContainerDto>>(src.ContainerList)))
                .ReverseMap()
                .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BulkList)))
                .ForMember(dest => dest.CargoList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.CargoList)))
                .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ContainerList)));

            CreateMap<LoadingPermit, LoadingPermitDto>()
            .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<LoadingPermitBulkDto>>(src.BulkList)))
            .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<LoadingPermitGeneralCargoDto>>(src.GeneralCargoList)))
            .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<LoadingPermitContainerDto>>(src.ContainerList)))
            .ReverseMap()
            .ForMember(dest => dest.BulkList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BulkList)))
            .ForMember(dest => dest.GeneralCargoList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.GeneralCargoList)))
            .ForMember(dest => dest.ContainerList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ContainerList)));
        }
    }
}
