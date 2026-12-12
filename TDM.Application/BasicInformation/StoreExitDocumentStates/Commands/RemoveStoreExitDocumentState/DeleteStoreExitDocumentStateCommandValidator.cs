using FluentValidation;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.RemoveStoreExitDocumentState
{
    public class DeleteStoreExitDocumentStateCommandValidator
        : AbstractValidator<DeleteStoreExitDocumentStateCommand>
    {
        public DeleteStoreExitDocumentStateCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
