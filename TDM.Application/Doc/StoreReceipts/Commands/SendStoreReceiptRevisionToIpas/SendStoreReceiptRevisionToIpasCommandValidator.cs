using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptRevisionToIpas
{
    public class SendStoreReceiptRevisionToIpasCommandValidator : AbstractValidator<SendStoreReceiptRevisionToIpasCommand>
    {
        public SendStoreReceiptRevisionToIpasCommandValidator()
        {
            RuleFor(x => x.StoreReceiptId).NotEmpty();
            RuleFor(x => x.Date).NotEmpty();
            RuleFor(x => x.Remark).NotEmpty();
        }
    }
}
