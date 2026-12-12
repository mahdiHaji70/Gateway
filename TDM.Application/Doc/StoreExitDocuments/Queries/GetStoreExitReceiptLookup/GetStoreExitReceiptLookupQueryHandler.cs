using AutoMapper;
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
        private readonly IMapper _mapper;
        private readonly IStoreReceiptHeadRepository _storeReceiptRepository;

        public GetStoreExitReceiptLookupQueryHandler(
            IMapper mapper,
            IStoreReceiptHeadRepository storeReceiptRepository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository)
            : base(currentUserService, userTerminalRepository)
        {
            _mapper = mapper;
            _storeReceiptRepository = storeReceiptRepository;
        }

        public async Task<PagedResult<StoreExitReceiptLookupDto>> Handle(
            GetStoreExitReceiptLookupQuery request,
            CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var result = await _storeReceiptRepository.GetForStoreExitLookupAsync(
                terminalCode, request.Search, request.PageNumber, request.PageSize, cancellationToken);

            return new PagedResult<StoreExitReceiptLookupDto>
            {
                Items = _mapper.Map<IReadOnlyList<StoreExitReceiptLookupDto>>(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
        }
    }
}
