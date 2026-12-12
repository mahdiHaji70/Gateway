using MediatR;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStates
{
    public record GetStoreExitDocumentStatesQuery(
        int PageNumber = 1,
        int PageSize = 10,
        string? Search = null) : IRequest<PagedResult<StoreExitDocumentStateDto>>;
}
