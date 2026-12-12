namespace TDM.Application.Doc.StoreExitDocuments.DTOs
{
    public class StoreExitReceiptLookupDto
    {
        public Guid Id { get; set; }
        public Guid IpasStoreReceiptId { get; set; }
        public string IpasStoreReceiptNo { get; set; } = string.Empty;
        public string ArrivalTypeCode { get; set; } = string.Empty;
        public string ArrivalTypeName { get; set; } = string.Empty;
        public string? ConsigneeName { get; set; }
        public string? StoreNames { get; set; }
        public string? CargoTypeName { get; set; }
        public string? IpasDeclarationNo { get; set; }
        public string? VoyageNoticeNo { get; set; }
    }
}
