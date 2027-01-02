using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptRevision
{
    public class RegisterStoreReceiptRevisionCommandValidator : AbstractValidator<RegisterStoreReceiptRevisionCommand>
    {
        public RegisterStoreReceiptRevisionCommandValidator()
        {
            RuleFor(x => x.ParentStoreReceiptId).NotEmpty();
            RuleFor(x => x.Operations)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(items => items.All(x => x != null))
                .WithMessage("A warehouse entry revision cannot be null.")
                .Must(items => items.Select(x => x.StoreReceiptOperationId).Distinct().Count() == items.Count)
                .WithMessage("An entry operation cannot be revised more than once in the same request.");
            RuleForEach(x => x.Operations).SetValidator(new StoreReceiptOperationRevisionValidator());
        }
    }

    public class StoreReceiptOperationRevisionValidator : AbstractValidator<StoreReceiptOperationRevision>
    {
        public StoreReceiptOperationRevisionValidator()
        {
            RuleFor(x => x.StoreReceiptOperationId).NotEmpty();
            RuleFor(x => x.StoreReceiptContainerGoodId).Must(id => !id.HasValue || id.Value != Guid.Empty);
            RuleFor(x => x.PackageId).NotEmpty();
            RuleFor(x => x.StoreId).NotEmpty();
            RuleFor(x => x.PackNb).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Weight).GreaterThanOrEqualTo(0);
        }
    }
}
