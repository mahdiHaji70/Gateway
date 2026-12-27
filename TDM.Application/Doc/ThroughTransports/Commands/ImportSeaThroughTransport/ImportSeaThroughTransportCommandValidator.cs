using FluentValidation;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportSeaThroughTransport
{
    public class ImportSeaThroughTransportCommandValidator : AbstractValidator<ImportSeaThroughTransportCommand>
    {
        public ImportSeaThroughTransportCommandValidator()
        {
            RuleFor(x => x.IpasThroughTransportId).NotEmpty();
        }
    }
}
