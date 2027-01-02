using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportConsolidatedStoreReceipt
{
    public class ImportConsolidatedStoreReceiptCommandValidator : AbstractValidator<ImportConsolidatedStoreReceiptCommand>
    {
        public ImportConsolidatedStoreReceiptCommandValidator()
        {
            RuleFor(x => x.RequestId).NotEmpty();
            RuleFor(x => x.TerminalCode).NotEmpty().MaximumLength(50);
        }
    }
}
