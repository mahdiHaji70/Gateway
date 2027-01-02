using MediatR;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Queries.GetConsolidateRequests
{
    public record GetConsolidateRequestsQuery(string TerminalCode, bool IsApproved = false)
        : IRequest<IEnumerable<ConsolidateRequestDto>>;
}
