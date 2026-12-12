using TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreExitDocumentExternalService
    {
        Task<SendLandExitDeliveryToIpasResponse> SendLandExitDeliveryToIpas(
            SendLandExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default);
    }
}
