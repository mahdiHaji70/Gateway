using TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreExitDocumentExternalService
    {
        Task<SendLandExitDeliveryToIpasCommandResponse> SendLandExitDeliveryToIpas(
            SendLandExitDeliveryToIpasCommandRequest request,
            CancellationToken cancellationToken = default);
    }
}
