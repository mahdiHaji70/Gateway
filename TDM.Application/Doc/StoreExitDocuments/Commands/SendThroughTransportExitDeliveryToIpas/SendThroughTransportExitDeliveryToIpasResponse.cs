namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas
{
    public class SendThroughTransportExitDeliveryToIpasResponse
    {
        public Guid StoreExitDocumentId { get; set; }
        public Guid IpasDeliveryId { get; set; }
        public bool IsSent { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
