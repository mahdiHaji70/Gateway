using MediatR;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.TransportTypes.Queries.GetTransportTypes
{
    public record GetTransportTypesQuery(int PageNumber = 1, int PageSize = 10, string? Search = null) : IRequest<PagedResult<TransportTypeDto>>;
}
