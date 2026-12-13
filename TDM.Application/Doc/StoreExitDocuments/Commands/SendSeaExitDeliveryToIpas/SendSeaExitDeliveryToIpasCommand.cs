using MediatR;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas
{
    public record SendSeaExitDeliveryToIpasCommand(Guid StoreExitDocumentId)
        : IRequest<SendSeaExitDeliveryToIpasResponse>;
}
