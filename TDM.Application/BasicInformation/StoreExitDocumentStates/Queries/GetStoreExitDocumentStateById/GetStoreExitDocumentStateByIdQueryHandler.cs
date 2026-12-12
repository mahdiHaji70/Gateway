using AutoMapper;
using MediatR;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStateById
{
    public class GetStoreExitDocumentStateByIdQueryHandler
        : IRequestHandler<GetStoreExitDocumentStateByIdQuery, StoreExitDocumentStateDto>
    {
        private readonly IRepository<StoreExitDocumentState> _repository;
        private readonly IMapper _mapper;

        public GetStoreExitDocumentStateByIdQueryHandler(
            IRepository<StoreExitDocumentState> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<StoreExitDocumentStateDto> Handle(
            GetStoreExitDocumentStateByIdQuery request,
            CancellationToken cancellationToken)
        {
            var state = await _repository.GetAsync(request.Id);
            if (state is null)
                throw new NotFoundException("Store exit document state");

            return _mapper.Map<StoreExitDocumentStateDto>(state);
        }
    }
}
