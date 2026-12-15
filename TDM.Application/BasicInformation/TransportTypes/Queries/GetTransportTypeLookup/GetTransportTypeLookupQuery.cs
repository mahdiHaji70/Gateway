using MediatR;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.TransportTypes.Queries.GetTransportTypeLookup
{
    public record GetTransportTypeLookupQuery(string? Search = null, int PageNumber = 1, int PageSize = 20)
        : IRequest<PagedResult<TransportTypeDto>>;
}
