using FluentValidation;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptDimensionsRevisionToIpas
{
    public class SendStoreReceiptDimensionsRevisionToIpasCommandValidator : AbstractValidator<SendStoreReceiptDimensionsRevisionToIpasCommand>
    {
        public SendStoreReceiptDimensionsRevisionToIpasCommandValidator()
        {
            RuleFor(x => x.StoreReceiptId).NotEmpty();
            RuleFor(x => x.Date).NotEmpty();
            RuleFor(x => x.Remark).NotEmpty();
        }
    }
}
