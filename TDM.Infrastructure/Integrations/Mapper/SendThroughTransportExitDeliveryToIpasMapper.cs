using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
using TDM.Infrastructure.Integrations.Requests;

namespace TDM.Infrastructure.Integrations.Mapper
{
    public class SendThroughTransportExitDeliveryToIpasMapper
    {
        public static SendThroughTransportExitDeliveryToIpasResponse Map(Guid response, Guid storeExitDocumentId)
        {
            return new SendThroughTransportExitDeliveryToIpasResponse
            {
                StoreExitDocumentId = storeExitDocumentId,
                IpasDeliveryId = response,
                IsSent = response != Guid.Empty
            };
        }

        public static SendThroughTransportExitDeliveryToIpasDto Map(SendThroughTransportExitDeliveryToIpasRequest request)
        {
            return new SendThroughTransportExitDeliveryToIpasDto
            {
                VoyageNoticeNo = request.VoyageNoticeNo,
                ThroughTransportsNo = request.ThroughTransportsNo,
                BillOfLadingId = request.BillOfLadingId,
                TerminalCode = request.TerminalCode,
                Date = request.Date,
                CarrierType = request.CarrierType,
                CarrierIdNumber = request.CarrierIdNumber,
                Remark = request.Remark,
                GeneralCargoList = request.GeneralCargoList,
                BulkList = request.BulkList,
                ContainerList = request.ContainerList
            };
        }
    }
}
