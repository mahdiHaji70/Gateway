using AutoMapper;
using MediatR;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;

namespace TDM.Application.BasicInformation.TransportTypes.Queries.GetTransportTypes
{
    public class GetTransportTypesQueryHandler : IRequestHandler<GetTransportTypesQuery, PagedResult<TransportTypeDto>>
    {
        private readonly ITransportTypeRepository _transportTypeRepository;
        private readonly IMapper _mapper;

        public GetTransportTypesQueryHandler(IMapper mapper,
            ITransportTypeRepository transportTypeRepository)
        {
            _transportTypeRepository = transportTypeRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<TransportTypeDto>> Handle(
        GetTransportTypesQuery request,
        CancellationToken cancellationToken)
        {
            var transportTypes = await _transportTypeRepository.GetPagedAsync(request.PageNumber, request.PageSize, request.Search);

            return _mapper.Map<PagedResult<TransportTypeDto>>(transportTypes);
        }
    }
}
