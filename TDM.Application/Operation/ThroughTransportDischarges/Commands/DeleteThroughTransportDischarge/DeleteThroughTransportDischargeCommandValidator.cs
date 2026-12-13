using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.DeleteThroughTransportDischarge
{

    public class DeleteThroughTransportDischargeCommandValidator : AbstractValidator<DeleteThroughTransportDischargeCommand>
    {
        public DeleteThroughTransportDischargeCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
