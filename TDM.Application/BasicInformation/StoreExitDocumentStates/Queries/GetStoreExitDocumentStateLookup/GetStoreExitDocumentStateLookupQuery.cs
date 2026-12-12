using MediatR;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStateLookup
{
    public record GetStoreExitDocumentStateLookupQuery(
        string? Search = null,
        int PageNumber = 1,
        int PageSize = 20) : IRequest<PagedResult<StoreExitDocumentStateDto>>;
}
