using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas
{
    public class SendThroughTransportExitDeliveryToIpasCommandValidator : AbstractValidator<SendThroughTransportExitDeliveryToIpasCommand>
    {
        public SendThroughTransportExitDeliveryToIpasCommandValidator()
        {
            RuleFor(x => x.StoreExitDocumentId).NotEmpty();
        }
    }
}
