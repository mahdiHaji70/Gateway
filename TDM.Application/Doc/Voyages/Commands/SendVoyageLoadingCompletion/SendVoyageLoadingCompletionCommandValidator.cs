using FluentValidation;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion
{
    public class SendVoyageLoadingCompletionCommandValidator : AbstractValidator<SendVoyageLoadingCompletionCommand>
    {
        public SendVoyageLoadingCompletionCommandValidator()
        {
            RuleFor(x => x.VoyageId).NotEmpty();
            RuleFor(x => x.TerminalCode).NotEmpty();
        }
    }
}
