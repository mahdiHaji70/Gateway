using TDM.Application.Doc.StoreReceipts.Commands.SendVesselLoadingToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreExitDocumentExternalService
    {
        Task<SendLandExitDeliveryToIpasResponse> SendLandExitDeliveryToIpas(
            SendLandExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default);

        Task<SendVesselLoadingToIpasResponse> SendVesselLoadingToIpas(
            SendVesselLoadingToIpasRequest request,
            CancellationToken cancellationToken = default);

        Task<SendSeaExitDeliveryToIpasResponse> SendSeaExitDeliveryToIpas(
            SendSeaExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default);

        Task<SendThroughTransportExitDeliveryToIpasResponse> SendThroughTransportExitDeliveryToIpas(
            SendThroughTransportExitDeliveryToIpasRequest request,
            CancellationToken cancellationToken = default);
    }
}
