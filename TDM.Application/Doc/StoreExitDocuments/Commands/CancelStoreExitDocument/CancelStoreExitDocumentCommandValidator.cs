using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.CancelStoreExitDocument
{
    public class CancelStoreExitDocumentCommandValidator : AbstractValidator<CancelStoreExitDocumentCommand>
    {
        public CancelStoreExitDocumentCommandValidator()
        {
            RuleFor(x => x.StoreExitDocumentId).NotEmpty();
        }
    }
}
