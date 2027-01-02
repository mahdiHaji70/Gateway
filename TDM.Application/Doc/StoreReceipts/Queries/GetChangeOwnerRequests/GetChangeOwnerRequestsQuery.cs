using MediatR;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Queries.GetChangeOwnerRequests
{
    public record GetChangeOwnerRequestsQuery(string TerminalCode, bool IsApproved = false)
        : IRequest<IEnumerable<ChangeOwnerRequestDto>>;
}
