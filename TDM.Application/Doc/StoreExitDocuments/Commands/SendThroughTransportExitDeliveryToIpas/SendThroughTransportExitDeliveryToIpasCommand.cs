using MediatR;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas
{
    public record SendThroughTransportExitDeliveryToIpasCommand(Guid StoreExitDocumentId)
        : IRequest<SendThroughTransportExitDeliveryResultDto>;
}
