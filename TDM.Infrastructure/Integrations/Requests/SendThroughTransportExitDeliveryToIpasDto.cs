using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;

namespace TDM.Infrastructure.Integrations.Requests
{
    public class SendThroughTransportExitDeliveryToIpasDto
    {
        public string VoyageNoticeNo { get; set; } = null!;
        public string ThroughTransportsNo { get; set; } = null!;
        public Guid BillOfLadingId { get; set; }
        public string TerminalCode { get; set; } = null!;
        public DateTime Date { get; set; }
        public int CarrierType { get; set; }
        public string CarrierIdNumber { get; set; } = null!;
        public string? Remark { get; set; }
        public List<ThroughTransportExitDeliveryGeneralCargo> GeneralCargoList { get; set; } = [];
        public List<ThroughTransportExitDeliveryBulk> BulkList { get; set; } = [];
        public List<string> ContainerList { get; set; } = [];
    }
}
