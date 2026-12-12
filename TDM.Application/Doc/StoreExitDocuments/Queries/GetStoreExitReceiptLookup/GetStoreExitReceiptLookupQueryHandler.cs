using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitReceiptLookup
{
    public class GetStoreExitReceiptLookupQueryHandler
        : StoreExitDocumentHandlerBase,
          IRequestHandler<GetStoreExitReceiptLookupQuery, PagedResult<StoreExitReceiptLookupDto>>
    {
        private readonly IStoreReceiptHeadRepository _storeReceiptRepository;

        public GetStoreExitReceiptLookupQueryHandler(
            IStoreReceiptHeadRepository storeReceiptRepository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository)
            : base(currentUserService, userTerminalRepository)
        {
            _storeReceiptRepository = storeReceiptRepository;
        }

        public async Task<PagedResult<StoreExitReceiptLookupDto>> Handle(
            GetStoreExitReceiptLookupQuery request,
            CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            return await _storeReceiptRepository.GetForStoreExitLookupAsync(
                terminalCode, request.Search, request.PageNumber, request.PageSize, cancellationToken);
        }
    }
}
