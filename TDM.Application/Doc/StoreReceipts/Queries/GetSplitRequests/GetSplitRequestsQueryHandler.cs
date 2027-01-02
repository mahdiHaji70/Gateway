using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Queries.GetSplitRequests
{
    public class GetSplitRequestsQueryHandler : IRequestHandler<GetSplitRequestsQuery, IEnumerable<SplitRequestDto>>
    {
        private readonly IStoreReceiptExternalService _externalService;

        public GetSplitRequestsQueryHandler(IStoreReceiptExternalService externalService)
        {
            _externalService = externalService;
        }

        public async Task<IEnumerable<SplitRequestDto>> Handle(
            GetSplitRequestsQuery request, CancellationToken cancellationToken)
        {
            return await _externalService.GetSplitRequests(request.TerminalCode, request.IsApproved, cancellationToken);
        }
    }
}
