using MediatR;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitReceiptLookup
{
    public record GetStoreExitReceiptLookupQuery(
        string? Search = null,
        int PageNumber = 1,
        int PageSize = 20) : IRequest<PagedResult<StoreExitReceiptLookupDto>>;
}
