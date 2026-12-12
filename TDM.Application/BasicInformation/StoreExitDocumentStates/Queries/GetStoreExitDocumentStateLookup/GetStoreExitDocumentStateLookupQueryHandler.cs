using AutoMapper;
using MediatR;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStateLookup
{
    public class GetStoreExitDocumentStateLookupQueryHandler
        : IRequestHandler<GetStoreExitDocumentStateLookupQuery, PagedResult<StoreExitDocumentStateDto>>
    {
        private readonly IStoreExitDocumentStateRepository _repository;
        private readonly IMapper _mapper;

        public GetStoreExitDocumentStateLookupQueryHandler(
            IStoreExitDocumentStateRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<StoreExitDocumentStateDto>> Handle(
            GetStoreExitDocumentStateLookupQuery request,
            CancellationToken cancellationToken)
        {
            var states = await _repository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.Search,
                cancellationToken);

            return _mapper.Map<PagedResult<StoreExitDocumentStateDto>>(states);
        }
    }
}
