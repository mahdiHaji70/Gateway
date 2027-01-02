namespace ExternalIntegration.Service.Domain.Entities
{
    public class ConsolidateRequest
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public string? Port { get; set; }
        public string? PortCode { get; set; }
        public string? Terminal { get; set; }
        public string TerminalCode { get; set; } = null!;
        public DateTime Date { get; set; }
        public string? Remark { get; set; }
        public string? State { get; set; }
        public string Owner { get; set; } = "[]";
        public string OwnerRep { get; set; } = "[]";
        public string? RequestRemark { get; set; }
        public DateTime? TaskRegisterDate { get; set; }
        public string SourceWarehouseReceipts { get; set; } = "[]";
        public string DestinationWarehouseReceipts { get; set; } = "[]";
        public bool IsApproved { get; set; }
    }
}
