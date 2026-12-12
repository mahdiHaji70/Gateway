using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.CreateStoreExitDocument
{
    public class CreateStoreExitDocumentCommandValidator : AbstractValidator<CreateStoreExitDocumentCommand>
    {
        public CreateStoreExitDocumentCommandValidator()
        {
            RuleFor(x => x.StoreReceiptId).NotEmpty();
            RuleFor(x => x.VehicleNumber).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LoadingPermitId).NotEmpty();
            RuleFor(x => x.Date).NotEmpty();
        }
    }
}
