using FluentValidation;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.UpdateStoreExitDocumentState
{
    public class UpdateStoreExitDocumentStateCommandValidator
        : AbstractValidator<UpdateStoreExitDocumentStateCommand>
    {
        public UpdateStoreExitDocumentStateCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        }
    }
}
