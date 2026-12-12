using AutoMapper;
using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocumentById
{
    public class GetStoreExitDocumentByIdQueryHandler
        : StoreExitDocumentHandlerBase,
          IRequestHandler<GetStoreExitDocumentByIdQuery, StoreExitDocumentDto>
    {
        private readonly IMapper _mapper;
        private readonly IStoreExitDocumentRepository _repository;

        public GetStoreExitDocumentByIdQueryHandler(
            IMapper mapper,
            IStoreExitDocumentRepository repository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository)
            : base(currentUserService, userTerminalRepository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<StoreExitDocumentDto> Handle(
            GetStoreExitDocumentByIdQuery request,
            CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var document = await _repository.GetByIdForTerminalAsync(request.Id, terminalCode, cancellationToken)
                ?? throw new NotFoundException("Store exit document");

            return _mapper.Map<StoreExitDocumentDto>(document);
        }
    }
}
