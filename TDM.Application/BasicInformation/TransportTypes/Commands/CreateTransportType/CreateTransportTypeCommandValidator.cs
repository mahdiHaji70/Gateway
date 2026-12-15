using FluentValidation;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.CreateTransportType
{
    public class CreateTransportTypeCommandValidator : AbstractValidator<CreateTransportTypeCommand>
    {
        public CreateTransportTypeCommandValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        }
    }
}
