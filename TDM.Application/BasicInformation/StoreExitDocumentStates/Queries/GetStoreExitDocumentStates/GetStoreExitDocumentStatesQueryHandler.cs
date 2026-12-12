using AutoMapper;
using MediatR;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStates
{
    public class GetStoreExitDocumentStatesQueryHandler
        : IRequestHandler<GetStoreExitDocumentStatesQuery, PagedResult<StoreExitDocumentStateDto>>
    {
        private readonly IStoreExitDocumentStateRepository _repository;
        private readonly IMapper _mapper;

        public GetStoreExitDocumentStatesQueryHandler(
            IStoreExitDocumentStateRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<StoreExitDocumentStateDto>> Handle(
            GetStoreExitDocumentStatesQuery request,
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
