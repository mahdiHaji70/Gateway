using AutoMapper;
using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocuments
{
    public class GetStoreExitDocumentsQueryHandler
        : StoreExitDocumentHandlerBase,
          IRequestHandler<GetStoreExitDocumentsQuery, PagedResult<StoreExitDocumentDto>>
    {
        private readonly IMapper _mapper;
        private readonly IStoreExitDocumentRepository _repository;

        public GetStoreExitDocumentsQueryHandler(
            IMapper mapper,
            IStoreExitDocumentRepository repository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository)
            : base(currentUserService, userTerminalRepository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<PagedResult<StoreExitDocumentDto>> Handle(
            GetStoreExitDocumentsQuery request,
            CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var result = await _repository.GetPagedForTerminalAsync(
                request.PageNumber,
                request.PageSize,
                terminalCode,
                request.Search,
                request.DateFrom,
                request.DateTo,
                request.StoreReceiptId,
                request.StateId,
                cancellationToken);

            return new PagedResult<StoreExitDocumentDto>
            {
                Items = _mapper.Map<IReadOnlyList<StoreExitDocumentDto>>(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
        }
    }
}
