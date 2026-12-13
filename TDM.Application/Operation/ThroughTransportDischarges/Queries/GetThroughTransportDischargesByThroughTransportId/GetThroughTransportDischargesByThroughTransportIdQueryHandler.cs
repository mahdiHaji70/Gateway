using AutoMapper;
using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischargesByThroughTransportId;

public class GetThroughTransportDischargesByThroughTransportIdQueryHandler : IRequestHandler<GetThroughTransportDischargesByThroughTransportIdQuery, List<ThroughTransportDischargeDto>>
{
    private readonly IThroughTransportDischargeRepository _repository;
    private readonly IMapper _mapper;

    public GetThroughTransportDischargesByThroughTransportIdQueryHandler(IThroughTransportDischargeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ThroughTransportDischargeDto>> Handle(GetThroughTransportDischargesByThroughTransportIdQuery request, CancellationToken cancellationToken)
    {
        var discharges = await _repository.GetByThroughTransportIdAsync(request.ThroughTransportId, cancellationToken);
        return _mapper.Map<List<ThroughTransportDischargeDto>>(discharges);
    }
}
