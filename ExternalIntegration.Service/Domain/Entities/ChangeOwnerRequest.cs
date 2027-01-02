namespace ExternalIntegration.Service.Domain.Entities
{
    public class ChangeOwnerRequest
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
        public string NewOwner { get; set; } = "[]";
        public string NewOwnerRep { get; set; } = "[]";
        public string? RequestRemark { get; set; }
        public string? TaskRegisterDate { get; set; }
        public string WarehouseReceipts { get; set; } = "[]";
        public bool IsApproved { get; set; }
    }
}
