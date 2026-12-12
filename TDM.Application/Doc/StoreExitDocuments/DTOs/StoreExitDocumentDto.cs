namespace TDM.Application.Doc.StoreExitDocuments.DTOs
{
    public class StoreExitDocumentDto
    {
        public Guid Id { get; set; }
        public string Serial { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public Guid? LoadingPermitId { get; set; }
        public Guid? StoreReceiptId { get; set; }
        public string? IpasStoreReceiptNo { get; set; }
        public string? StoreNames { get; set; }
        public string? ArrivalTypeCode { get; set; }
        public string? ArrivalTypeName { get; set; }
        public Guid? CargoTypeId { get; set; }
        public string? CargoTypeName { get; set; }
        public string StateCode { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public long PackNb { get; set; }
        public decimal Weight { get; set; }
        public Guid? IpasDeliveryId { get; set; }
        public int? IpasDeliverySerialNo { get; set; }
        public int MyProperty { get; set; }
    }
}
