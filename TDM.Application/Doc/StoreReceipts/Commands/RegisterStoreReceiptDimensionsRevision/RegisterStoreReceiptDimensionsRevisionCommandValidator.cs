using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptDimensionsRevision
{
    public class RegisterStoreReceiptDimensionsRevisionCommandValidator : AbstractValidator<RegisterStoreReceiptDimensionsRevisionCommand>
    {
        public RegisterStoreReceiptDimensionsRevisionCommandValidator()
        {
            RuleFor(x => x.ParentStoreReceiptId).NotEmpty();
            RuleFor(x => x.Operations)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(items => items.All(x => x != null))
                .WithMessage("A dimensions revision cannot be null.")
                .Must(items => items.Select(x => x.StoreReceiptOperationId).Distinct().Count() == items.Count)
                .WithMessage("An entry operation cannot be revised more than once in the same request.");
            RuleForEach(x => x.Operations).SetValidator(new StoreReceiptOperationDimensionsRevisionValidator());
        }
    }

    public class StoreReceiptOperationDimensionsRevisionValidator : AbstractValidator<StoreReceiptOperationDimensionsRevision>
    {
        public StoreReceiptOperationDimensionsRevisionValidator()
        {
            RuleFor(x => x.StoreReceiptOperationId).NotEmpty();
            RuleFor(x => x).Must(x => x.Width.HasValue || x.Height.HasValue || x.Length.HasValue)
                .WithMessage("At least one dimension is required.");
            RuleFor(x => x.Width).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Height).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Length).GreaterThanOrEqualTo(0);
        }
    }
}
