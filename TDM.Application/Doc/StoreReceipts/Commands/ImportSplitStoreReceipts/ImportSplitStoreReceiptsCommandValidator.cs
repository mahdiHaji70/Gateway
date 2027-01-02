using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportSplitStoreReceipts
{
    public class ImportSplitStoreReceiptsCommandValidator : AbstractValidator<ImportSplitStoreReceiptsCommand>
    {
        public ImportSplitStoreReceiptsCommandValidator()
        {
            RuleFor(x => x.RequestId).NotEmpty();
            RuleFor(x => x.TerminalCode).NotEmpty().MaximumLength(50);
        }
    }
}
