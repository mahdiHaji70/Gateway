using FluentValidation;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportLandThroughTransport
{
    public class ImportLandThroughTransportCommandValidator : AbstractValidator<ImportLandThroughTransportCommand>
    {
        public ImportLandThroughTransportCommandValidator()
        {
            RuleFor(x => x.IpasThroughTransportId).NotEmpty();
        }
    }
}
