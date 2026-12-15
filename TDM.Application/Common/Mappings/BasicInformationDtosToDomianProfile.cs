using TDM.Application.Doc.Voyages.DTOs;
using AutoMapper;
using TDM.Application.BasicInformation.CargoTypes.DTOs;
using TDM.Application.BasicInformation.Cities.DTOs;
using TDM.Application.BasicInformation.Commodities.DTOs;
using TDM.Application.BasicInformation.Companies.DTOs;
using TDM.Application.BasicInformation.Containers.DTOs;
using TDM.Application.BasicInformation.ContainerTypesAndSizes.DTOs;
using TDM.Application.BasicInformation.Countries.DTOs;
using TDM.Application.BasicInformation.Packages.DTOs;
using TDM.Application.BasicInformation.Stores.DTOs;
using TDM.Application.BasicInformation.StoreTypes.DTOs;
using TDM.Application.BasicInformation.Terminals.DTOs;
using TDM.Application.BasicInformation.Traffics.DTOs;
using TDM.Application.BasicInformation.OperationTypes.DTOs;
using TDM.Application.BasicInformation.Services.DTOs;
using TDM.Application.BasicInformation.UsersTerminal.DTOs;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;
using TDM.Application.Common.Models;
using TDM.Application.Doc.DeclarationItems.DTOs;
using TDM.Application.Doc.Declarations.DTOs;
using TDM.Application.Doc.Manifests.DTOs;
using TDM.Application.Operation.TerminalDischarges.DTOs;
using TDM.Application.Operation.TerminalDischarges.Queries.GetTerminalDischargeByDeclarationNo;
using TDM.Application.Operation.VesselDischarges.DTOs;
using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Application.Doc.StoreExitDocuments.DTOs;
using TDM.Domain.Entities;

namespace TDM.Application.Common.Mappings
{
    public class BasicInformationDtosToDomianProfile : Profile
    {
        public BasicInformationDtosToDomianProfile()
        {
            CreateMap(typeof(PagedResult<>), typeof(PagedResult<>));

            CreateMap<Company, CompanyDto>();
            CreateMap<Company, CompanyLookupDto>();

            CreateMap<Commodity, CommodityDto>();

            CreateMap<Traffic, TrafficDto>();
            CreateMap<Voyage, VoyageDto>();

            CreateMap<OperationType, OperationTypeDto>();
            CreateMap<StoreExitDocumentState, StoreExitDocumentStateDto>();

            CreateMap<Service, ServiceDto>();

            CreateMap<Package, PackageDto>();

            CreateMap<Country, CountryDto>();

            CreateMap<City, CityDto>();

            CreateMap<Terminal, TerminalDto>();

            CreateMap<UserTerminal, UserTerminalDto>();

            CreateMap<Declaration, DeclarationDto>();
            CreateMap<Declaration, DeclarationLookupDto>();

            CreateMap<DeclarationItem, DeclarationItemDto>()
                .ForMember(dest => dest.IpasDeclarationNo, opt => opt.MapFrom(src => src.Declaration.IpasDeclarationNo));
            CreateMap<DeclarationItem, DeclarationItemLookupDto>()
                .ForMember(dest => dest.IpasDeclarationNo, opt => opt.MapFrom(src => src.Declaration.IpasDeclarationNo));

            CreateMap<ManifestItem, ManifestItemDto>()
                .ForMember(dest => dest.TrafficCode, opt => opt.MapFrom(src => src.Traffic.Code))
                .ForMember(dest => dest.TrafficName, opt => opt.MapFrom(src => src.Traffic.Name))
                .ForMember(dest => dest.ConsigneeName, opt => opt.MapFrom(src => src.Consignee.Name))
                .ForMember(dest => dest.ConsigneeNationalId, opt => opt.MapFrom(src => src.Consignee.NationalId))
                .ForMember(dest => dest.CargoTypeName, opt => opt.MapFrom(src => src.CargoType.Name))
                .ForMember(dest => dest.ShipAgentName, opt => opt.MapFrom(src => src.ShipAgent.Name))
                .ForMember(dest => dest.ShipAgentNationalId, opt => opt.MapFrom(src => src.ShipAgent.NationalId));

            CreateMap<ManifestGood, ManifestGoodDto>()
                .ForMember(dest => dest.HSCode, opt => opt.MapFrom(src => src.Commodity.HsCode))
                .ForMember(dest => dest.CommodityName, opt => opt.MapFrom(src => src.Commodity.Name))
                .ForMember(dest => dest.PackageCode, opt => opt.MapFrom(src => src.Package.Code))
                .ForMember(dest => dest.PackageName, opt => opt.MapFrom(src => src.Package.Name));

            CreateMap<ManifestContainer, ManifestContainerDto>()
                .ForMember(dest => dest.ContainerNo, opt => opt.MapFrom(src => src.Container.No))
                .ForMember(dest => dest.ContainerTypeAndSizeCode, opt => opt.MapFrom(src => src.Container.ContainerTypeAndSize.TypeAndSizeCode));

            CreateMap<ManifestContainerGood, ManifestContainerGoodDto>()
                .ForMember(dest => dest.HSCode, opt => opt.MapFrom(src => src.Commodity.HsCode))
                .ForMember(dest => dest.CommodityName, opt => opt.MapFrom(src => src.Commodity.Name))
                .ForMember(dest => dest.PackageCode, opt => opt.MapFrom(src => src.Package.Code))
                .ForMember(dest => dest.PackageName, opt => opt.MapFrom(src => src.Package.Name));


            CreateMap<ContainerTypeAndSize, ContainerTypeAndSizeDto>();
            CreateMap<CargoType, CargoTypeDto>();

            CreateMap<StoreReceiptHead, StoreReceiptHeadDto>()
                .ForMember(x => x.ParentIds, o => o.MapFrom(x => x.Parents.Select(p => p.ParentStoreReceiptHeadId)))
                .ForMember(x => x.StoreReceiptStatusCode, o => o.MapFrom(x => x.StoreReceiptStatus.Code))
                .ForMember(x => x.StoreReceiptStatusName, o => o.MapFrom(x => x.StoreReceiptStatus.Name));
            CreateMap<StoreReceiptHead, StoreExitReceiptLookupDto>()
                .ForMember(dest => dest.ArrivalTypeCode, opt => opt.MapFrom(src => src.ArrivalType.Code))
                .ForMember(dest => dest.ArrivalTypeName, opt => opt.MapFrom(src => src.ArrivalType.Name))
                .ForMember(dest => dest.ConsigneeName, opt => opt.MapFrom(src => src.Consignee.Name))
                .ForMember(dest => dest.CargoTypeName, opt => opt.MapFrom(src => src.CargoType.Name))
                .ForMember(dest => dest.IpasDeclarationNo, opt => opt.MapFrom(src => src.Declaration == null ? null : src.Declaration.IpasDeclarationNo));
            CreateMap<StoreExitDocument, StoreExitDocumentDto>()
                .ForMember(dest => dest.StoreReceiptId, opt => opt.MapFrom(src => src.StoreReceiptHeadId))
                .ForMember(dest => dest.IpasStoreReceiptNo, opt => opt.MapFrom(src => src.StoreReceiptHead == null ? null : src.StoreReceiptHead.IPASStoreReceiptNo))
                .ForMember(dest => dest.ArrivalTypeCode, opt => opt.MapFrom(src => src.StoreReceiptHead == null ? null : src.StoreReceiptHead.ArrivalType.Code))
                .ForMember(dest => dest.ArrivalTypeName, opt => opt.MapFrom(src => src.StoreReceiptHead == null ? null : src.StoreReceiptHead.ArrivalType.Name))
                .ForMember(dest => dest.CargoTypeId, opt => opt.MapFrom(src => src.StoreReceiptHead == null ? (Guid?)null : src.StoreReceiptHead.CargoTypeId))
                .ForMember(dest => dest.CargoTypeName, opt => opt.MapFrom(src => src.StoreReceiptHead == null ? null : src.StoreReceiptHead.CargoType.Name))
                .ForMember(dest => dest.StateCode, opt => opt.MapFrom(src => src.StoreExitDocumentState.Code))
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StoreExitDocumentState.Name))
                .ForMember(dest => dest.PackNb, opt => opt.MapFrom(src => src.StoreReceiptOperations.Sum(operation => operation.PackNb)))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.StoreReceiptOperations.Sum(operation => operation.Weight)));    
                
            CreateMap<StoreReceiptGood, StoreReceiptGoodDto>()
                .ForMember(x => x.CommodityName, o => o.MapFrom(x => x.Commodity.Name))
                .ForMember(x => x.HsCode, o => o.MapFrom(x => x.Commodity.HsCode))
                .ForMember(x => x.PackageName, o => o.MapFrom(x => x.Package.Name))
                .ForMember(x => x.PackageTypeCode, o => o.MapFrom(x => x.Package.Code));
            CreateMap<StoreReceiptContainer, StoreReceiptContainerDto>()
                .ForMember(x => x.ContainerNo, o => o.MapFrom(x => x.Container.No))
                .ForMember(x => x.ContainerTypeAndSizeCode,
                    o => o.MapFrom(x => x.Container.ContainerTypeAndSize.TypeAndSizeCode));
            CreateMap<StoreReceiptContainerGood, StoreReceiptContainerGoodDto>()
                .ForMember(x => x.CommodityName, o => o.MapFrom(x => x.Commodity.Name))
                .ForMember(x => x.HsCode, o => o.MapFrom(x => x.Commodity.HsCode))
                .ForMember(x => x.PackageName, o => o.MapFrom(x => x.Package.Name))
                .ForMember(x => x.PackageTypeCode, o => o.MapFrom(x => x.Package.Code));

            CreateMap<StoreType, StoreTypeDto>();

            CreateMap<Store, StoreDto>();

            CreateMap<TerminalDischarge, TerminalDischargeDto>()
                .ForMember(x => x.TransportTypeName, o => o.MapFrom(x => x.TransportType == null ? null : x.TransportType.Name))
                .ForMember(dest => dest.CargoTypeId, opt => opt.MapFrom(src => src.DeclarationItem.CargoTypeId))
                .ForMember(dest => dest.CargoTypeName, opt => opt.MapFrom(src => src.DeclarationItem.CargoType.Name))
                .ForMember(dest => dest.IpasDeclarationNo, opt => opt.MapFrom(src => src.DeclarationItem.Declaration.IpasDeclarationNo))
                .ForMember(dest => dest.DeclarationId, opt => opt.MapFrom(src => src.DeclarationItem.Declaration.Id))
                .ForMember(dest => dest.IsSend, opt => opt.MapFrom(src => src.IpasTerminalDischargeId != null));


            CreateMap<DeclarationContainer, DeclarationContainerDto>()
                .ForMember(dest => dest.ContainerNo, opt => opt.MapFrom(src => src.Container.No))
                .ForMember(dest => dest.ContainerTypeAndSize, opt => opt.MapFrom(src => src.Container.ContainerTypeAndSize.TypeAndSize));


            CreateMap<DeclarationContainerGood, DeclarationContainerGoodDto>()
                .ForMember(dest => dest.CommodityName, opt => opt.MapFrom(src => src.Commodity.Name))
                .ForMember(dest => dest.PackageName, opt => opt.MapFrom(src => src.Package.Name));

            CreateMap<Container, ContainerDto>()
                .ForMember(dest => dest.ContainerTypeAndSize, opt => opt.MapFrom(src => src.ContainerTypeAndSize.TypeAndSize))
                .ForMember(dest => dest.ContainerTypeAndSizeCode, opt => opt.MapFrom(src => src.ContainerTypeAndSize.TypeAndSizeCode));
            CreateMap<IpasGoodwayBillsResponse, IpasGoodwayBillsRequest>();

            CreateMap<VesselDischarge, VesselDischargeDto>()
                .ForMember(x => x.TransportTypeName, o => o.MapFrom(x => x.TransportType == null ? null : x.TransportType.Name))
                .ForMember(dest => dest.StoreName, opt => opt.MapFrom(src => src.Store.Name))
                .ForMember(dest => dest.ManifestItemNo, opt => opt.MapFrom(src => src.ManifestItem.ManifestItemNo))
                .ForMember(dest => dest.ManifestNo, opt => opt.MapFrom(src => src.ManifestItem.ManifestNo))
                .ForMember(dest => dest.IpasVesselDischargeId, opt => opt.MapFrom(src => src.IpasVesselDischargeId))
                .ForMember(dest => dest.ContainerNo, opt => opt.MapFrom(src => src.ManifestContainer == null ? null : src.ManifestContainer.Container.No))
                .ForMember(dest => dest.IsSend, opt => opt.MapFrom(src => src.IpasVesselDischargeId.HasValue));


        }
    }
}
