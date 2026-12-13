using AutoMapper;
using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Exceptions;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas
{
    public class SendThroughTransportDischargeToIpasCommandHandler
        : IRequestHandler<SendThroughTransportDischargeToIpasCommand, List<SendThroughTransportDischargeResultDto>>
    {
        private readonly IThroughTransportDischargeRepository _throughTransportDischargeRepository;
        private readonly IThroughTransportDischargeExternalService _throughTransportDischargeExternalService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public SendThroughTransportDischargeToIpasCommandHandler(IThroughTransportDischargeRepository throughTransportDischargeRepository,
            IThroughTransportDischargeExternalService throughTransportDischargeExternalService, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _throughTransportDischargeRepository = throughTransportDischargeRepository;
            _throughTransportDischargeExternalService = throughTransportDischargeExternalService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SendThroughTransportDischargeResultDto>> Handle(SendThroughTransportDischargeToIpasCommand request, CancellationToken cancellationToken)
        {
            var throughTransportDischarges = await _throughTransportDischargeRepository
                .GetUnsentThroughTransportDischargesToIpasAsync(request.ThroughTransportId, cancellationToken);

            if (throughTransportDischarges.Count == 0)
                throw new NotFoundException("Through transport discharge records not found for IPAS submission");

            var sendThroughTransportDischargeToIpasRequests = SendThroughTransportDischargeToIpasRequestMapper.Map(throughTransportDischarges);
            var response = await _throughTransportDischargeExternalService.SendThroughTransportDischargeToIpas(
                sendThroughTransportDischargeToIpasRequests, cancellationToken);

            throughTransportDischarges.Join(
                response.Where(x => x.IpasThroughTransportDischargeId.HasValue && x.IpasThroughTransportDischargeId != Guid.Empty),
                discharge => discharge.Id,
                result => result.ThroughTransportDischargeId,
                (discharge, result) => new { Discharge = discharge, Response = result })
                .ToList()
                .ForEach(pair => pair.Discharge.SetIpasReceived(pair.Response.IpasThroughTransportDischargeId!.Value, DateTime.Now));

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<List<SendThroughTransportDischargeResultDto>>(response);
        }
    }
}
