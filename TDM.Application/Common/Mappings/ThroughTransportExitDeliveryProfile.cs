using AutoMapper;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Common.Mappings
{
    public class ThroughTransportExitDeliveryProfile : Profile
    {
        public ThroughTransportExitDeliveryProfile()
        {
            CreateMap<SendThroughTransportExitDeliveryToIpasResponse, SendThroughTransportExitDeliveryResultDto>();
        }
    }
}
