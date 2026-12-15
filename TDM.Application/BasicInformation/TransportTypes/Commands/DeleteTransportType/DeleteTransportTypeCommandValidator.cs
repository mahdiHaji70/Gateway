using FluentValidation;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.DeleteTransportType
{
    public class DeleteTransportTypeCommandValidator : AbstractValidator<DeleteTransportTypeCommand>
    {
        public DeleteTransportTypeCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
