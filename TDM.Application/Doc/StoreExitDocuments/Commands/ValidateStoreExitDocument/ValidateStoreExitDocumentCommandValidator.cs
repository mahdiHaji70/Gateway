using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument
{
    public class ValidateStoreExitDocumentCommandValidator : AbstractValidator<ValidateStoreExitDocumentCommand>
    {
        public ValidateStoreExitDocumentCommandValidator()
        {
            RuleFor(x => x.StoreExitDocumentId).NotEmpty();
            RuleFor(x => x.PackNb).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Weight).GreaterThan(0);
        }
    }
}
