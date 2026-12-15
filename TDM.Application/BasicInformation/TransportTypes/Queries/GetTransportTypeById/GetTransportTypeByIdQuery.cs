using MediatR;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.TransportTypes.Queries.GetTransportTypeById
{
    public record GetTransportTypeByIdQuery(Guid Id) : IRequest<TransportTypeDto>;
}
