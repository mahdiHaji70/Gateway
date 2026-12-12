using MediatR;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas
{
    public record SendLandExitDeliveryToIpasCommand(Guid StoreExitDocumentId)
        : IRequest<SendLandExitDeliveryToIpasCommandResponse>;
}
