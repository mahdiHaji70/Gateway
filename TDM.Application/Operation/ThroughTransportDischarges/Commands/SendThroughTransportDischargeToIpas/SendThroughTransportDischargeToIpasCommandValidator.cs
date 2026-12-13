using FluentValidation;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas
{
    public class SendThroughTransportDischargeToIpasCommandValidator : AbstractValidator<SendThroughTransportDischargeToIpasCommand>
    {
        public SendThroughTransportDischargeToIpasCommandValidator()
        {
            RuleFor(x => x.ThroughTransportId).NotEmpty();
        }
    }
}
