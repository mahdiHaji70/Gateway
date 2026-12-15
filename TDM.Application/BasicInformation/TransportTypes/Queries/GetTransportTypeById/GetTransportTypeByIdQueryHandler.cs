using AutoMapper;
using MediatR;
using TDM.Application.BasicInformation.TransportTypes.DTOs;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.BasicInformation.TransportTypes.Queries.GetTransportTypeById
{
    public class GetTransportTypeByIdQueryHandler:IRequestHandler<GetTransportTypeByIdQuery, TransportTypeDto>
    {
        private readonly IRepository<TransportType> _transportTypeRepository;
        private readonly IMapper _mapper;

        public GetTransportTypeByIdQueryHandler(IMapper mapper,
            IRepository<TransportType> transportTypeRepository)
        {
            _transportTypeRepository = transportTypeRepository;
            _mapper = mapper;
        }

        public async Task<TransportTypeDto> Handle(GetTransportTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var transportType = await _transportTypeRepository.GetAsync(request.Id);

            if (transportType == null)
                throw new NotFoundException("TransportType");

            return _mapper.Map<TransportTypeDto>(transportType);

        }
    
}
}
