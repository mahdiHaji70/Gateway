namespace TDM.Infrastructure.Integrations.Responses
{
    public class TallyQuantityVarianceResponse
    {
        public string TerminalCode { get; set; } = string.Empty;
        public Guid Id { get; set; }
        public Guid VoyageId { get; set; }
        public string VoyageNoticeNo { get; set; } = string.Empty;
        public string Berth { get; set; } = string.Empty;
        public string Vessel { get; set; } = string.Empty;
        public string VoyageShippingLineId { get; set; } = string.Empty;
        public string VoyageShippingLine { get; set; } = string.Empty;
        public string ShippingAgent { get; set; } = string.Empty;
        public string ShippingAgentIdNumber { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public bool IsApprovedByAgent { get; set; }
        public bool IsApprovedByOperator { get; set; }
        public List<TallyQuantityVarianceBillOfLadingResponse> BillOfLadings { get; set; } = [];
        public List<TallyQuantityVarianceApproverResponse> Approvers { get; set; } = [];
    }
}
