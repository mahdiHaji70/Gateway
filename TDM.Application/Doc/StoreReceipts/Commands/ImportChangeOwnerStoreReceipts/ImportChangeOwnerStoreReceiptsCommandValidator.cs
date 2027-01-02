using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.ImportChangeOwnerStoreReceipts
{
    public class ImportChangeOwnerStoreReceiptsCommandValidator : AbstractValidator<ImportChangeOwnerStoreReceiptsCommand>
    {
        public ImportChangeOwnerStoreReceiptsCommandValidator()
        {
            RuleFor(x => x.RequestId).NotEmpty();
            RuleFor(x => x.TerminalCode).NotEmpty().MaximumLength(50);
        }
    }
}
