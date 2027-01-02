using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Queries.GetChangeOwnerRequests
{
    public class GetChangeOwnerRequestsQueryHandler : IRequestHandler<GetChangeOwnerRequestsQuery, IEnumerable<ChangeOwnerRequestDto>>
    {
        private readonly IStoreReceiptExternalService _externalService;

        public GetChangeOwnerRequestsQueryHandler(IStoreReceiptExternalService externalService)
        {
            _externalService = externalService;
        }

        public async Task<IEnumerable<ChangeOwnerRequestDto>> Handle(
            GetChangeOwnerRequestsQuery request, CancellationToken cancellationToken)
        {
            return await _externalService.GetChangeOwnerRequests(request.TerminalCode, request.IsApproved, cancellationToken);
        }
    }
}
