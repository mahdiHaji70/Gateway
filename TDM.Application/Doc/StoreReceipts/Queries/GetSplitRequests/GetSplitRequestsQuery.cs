using MediatR;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Queries.GetSplitRequests
{
    public record GetSplitRequestsQuery(string TerminalCode, bool IsApproved = false)
        : IRequest<IEnumerable<SplitRequestDto>>;
}
