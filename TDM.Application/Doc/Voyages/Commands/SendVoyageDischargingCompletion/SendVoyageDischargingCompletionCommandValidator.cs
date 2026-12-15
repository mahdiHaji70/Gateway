using FluentValidation;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion
{
    public class SendVoyageDischargingCompletionCommandValidator : AbstractValidator<SendVoyageDischargingCompletionCommand>
    {
        public SendVoyageDischargingCompletionCommandValidator()
        {
            RuleFor(x => x.VoyageId).NotEmpty();
            RuleFor(x => x.TerminalCode).NotEmpty();
        }
    }
}
