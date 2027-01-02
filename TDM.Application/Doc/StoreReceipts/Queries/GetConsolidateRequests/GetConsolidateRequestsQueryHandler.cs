using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Queries.GetConsolidateRequests
{
    public class GetConsolidateRequestsQueryHandler : IRequestHandler<GetConsolidateRequestsQuery, IEnumerable<ConsolidateRequestDto>>
    {
        private readonly IStoreReceiptExternalService _externalService;

        public GetConsolidateRequestsQueryHandler(IStoreReceiptExternalService externalService)
        {
            _externalService = externalService;
        }

        public async Task<IEnumerable<ConsolidateRequestDto>> Handle(
            GetConsolidateRequestsQuery request, CancellationToken cancellationToken)
        {
            return await _externalService.GetConsolidateRequests(request.TerminalCode, request.IsApproved, cancellationToken);
        }
    }
}
