using AutoMapper;
using TDM.Domain.Entities;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas;

namespace TDM.Application.Common.Mappings
{
    public class ThroughTransportDischargeProfile : Profile
    {
        public ThroughTransportDischargeProfile()
        {
            CreateMap<ThroughTransportDischarge, ThroughTransportDischargeDto>()
                .ForMember(x => x.StoreName, o => o.MapFrom(x => x.Store == null ? null : x.Store.Name))
                .ForMember(x => x.ThroughTransportNo, o => o.MapFrom(x => x.ThroughTransport.No))
                .ForMember(x => x.ContainerNo, o => o.MapFrom(x => x.ThroughTransportContainer == null ? null : x.ThroughTransportContainer.Container.No))
                .ForMember(x => x.IsSend, o => o.MapFrom(x => x.IpasThroughTransportDischargeId.HasValue));
            CreateMap<SendThroughTransportDischargeToIpasResponse, SendThroughTransportDischargeResultDto>();
        }
    }
}
