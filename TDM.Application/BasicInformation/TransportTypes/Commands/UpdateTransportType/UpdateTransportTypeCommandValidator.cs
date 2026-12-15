using FluentValidation;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.UpdateTransportType
{
    public class UpdateTransportTypeCommandValidator: AbstractValidator<UpdateTransportTypeCommand>
    {
        public UpdateTransportTypeCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
           
        }
    }
}
