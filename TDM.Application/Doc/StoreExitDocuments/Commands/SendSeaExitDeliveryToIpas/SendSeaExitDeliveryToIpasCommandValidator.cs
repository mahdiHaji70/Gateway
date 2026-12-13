using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas
{
    public class SendSeaExitDeliveryToIpasCommandValidator : AbstractValidator<SendSeaExitDeliveryToIpasCommand>
    {
        public SendSeaExitDeliveryToIpasCommandValidator()
        {
            RuleFor(x => x.StoreExitDocumentId).NotEmpty();
        }
    }
}
