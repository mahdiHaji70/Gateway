using MediatR;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocuments
{
    public record GetStoreExitDocumentsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        string? Search = null,
        DateTime? DateFrom = null,
        DateTime? DateTo = null,
        Guid? StoreReceiptId = null,
        Guid? StateId = null)
        : IRequest<PagedResult<StoreExitDocumentDto>>;
}
