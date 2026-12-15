using AutoMapper;
using MediatR;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.TransportTypes.Queries.GetTransportTypeLookup
{
    public class GetTransportTypeLookupQueryHandler : IRequestHandler<GetTransportTypeLookupQuery, PagedResult<TransportTypeDto>>
    {
        private readonly ITransportTypeRepository _repository;
        private readonly IMapper _mapper;

        public GetTransportTypeLookupQueryHandler(ITransportTypeRepository repository, IMapper mapper)
        { _repository = repository; _mapper = mapper; }

        public async Task<PagedResult<TransportTypeDto>> Handle(GetTransportTypeLookupQuery request, CancellationToken cancellationToken)
            => _mapper.Map<PagedResult<TransportTypeDto>>(await _repository.GetPagedAsync(request.PageNumber, request.PageSize, request.Search));
    }
}
