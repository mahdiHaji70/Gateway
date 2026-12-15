using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Application.Operation.VesselDischarges.Commands.SendVesselDischargeRevisionToIpas
{
    public class SendVesselDischargeRevisionToIpasCommandValidator : AbstractValidator<SendVesselDischargeRevisionToIpasCommand>
    {
        public SendVesselDischargeRevisionToIpasCommandValidator()
        {
            RuleFor(x => x.ManifestItemId)
           .NotEmpty();

        }
    }
}
