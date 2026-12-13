namespace TDM.Application.Doc.StoreExitDocuments.DTOs
{
    public class SendThroughTransportExitDeliveryResultDto
    {
        public Guid StoreExitDocumentId { get; set; }
        public Guid IpasDeliveryId { get; set; }
        public bool IsSent { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
