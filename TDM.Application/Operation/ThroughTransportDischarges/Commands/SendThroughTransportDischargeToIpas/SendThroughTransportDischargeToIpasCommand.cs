using MediatR;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas
{
    public class SendThroughTransportDischargeToIpasCommand : IRequest<List<SendThroughTransportDischargeResultDto>>
    {
        public Guid ThroughTransportId { get; set; }

        public SendThroughTransportDischargeToIpasCommand(Guid throughTransportId)
        {
            ThroughTransportId = throughTransportId;
        }
    }
}
