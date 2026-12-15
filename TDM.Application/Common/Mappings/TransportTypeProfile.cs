using AutoMapper;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Domain.Entities;

namespace TDM.Application.Common.Mappings
{
    public class TransportTypeProfile : Profile
    {
        public TransportTypeProfile() => CreateMap<TransportType, TransportTypeDto>();
    }
}
