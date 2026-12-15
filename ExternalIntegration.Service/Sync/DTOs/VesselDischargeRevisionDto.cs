
namespace ExternalIntegration.Service.Sync.DTOs
{
    public class VesselDischargeRevisionDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string VoyageNoticeNo { get; set; } = null!;
        public string TerminalCode { get; set; } = null!;
        public Guid BillOfLadingId { get; set; }
        public string TallyMan { get; set; } = null!;
        public string CarrierIdNumber { get; set; } = null!;
        public int CarrierType { get; set; }
        public decimal CarrierEmptyWeight { get; set; }
        public decimal CarrierFullWeight { get; set; }
        public DateTime GateInDateTime { get; set; }
        public DateTime GateOutDateTime { get; set; }
        public bool IsFullyDischargedNoticed { get; set; }
        public string? Remark { get; set; }

        public List<GeneralCargoVesselDischargeRevisionDto> GeneralCargoList { get; set; } = [];
        public List<BulkVesselDischargeRevisionDto> BulkList { get; set; } = [];
        public List<ContainerVesselDischargeRevisionDto> ContainerList { get; set; } = [];

    }
}
