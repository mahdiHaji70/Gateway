using FluentValidation;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.CreateStoreExitDocumentState
{
    public class CreateStoreExitDocumentStateCommandValidator
        : AbstractValidator<CreateStoreExitDocumentStateCommand>
    {
        public CreateStoreExitDocumentStateCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        }
    }
}
