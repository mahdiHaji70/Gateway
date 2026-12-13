using AutoMapper;
using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischargeById
{
    public class GetThroughTransportDischargeByIdQueryHandler : IRequestHandler<GetThroughTransportDischargeByIdQuery, ThroughTransportDischargeDto>
    {
        private readonly IThroughTransportDischargeRepository _throughTransportDischargeRepository;
        private readonly IMapper _mapper;

        public GetThroughTransportDischargeByIdQueryHandler(IMapper mapper,
            IThroughTransportDischargeRepository throughTransportDischargeRepository)
        {
            _throughTransportDischargeRepository = throughTransportDischargeRepository;
            _mapper = mapper;
        }

        public async Task<ThroughTransportDischargeDto> Handle(GetThroughTransportDischargeByIdQuery request, CancellationToken cancellationToken)
        {
            var throughTransportDischarge = await _throughTransportDischargeRepository.GetForDetailsAsync(request.Id, cancellationToken);

            if (throughTransportDischarge == null)
                throw new NotFoundException("Vessel discharge");

            return _mapper.Map<ThroughTransportDischargeDto>(throughTransportDischarge);

        }

    }
}
