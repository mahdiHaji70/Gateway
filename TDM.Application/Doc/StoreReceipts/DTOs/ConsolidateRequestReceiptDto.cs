namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ConsolidateRequestReceiptDto
    {
        public Guid TransactionId { get; set; }
        public Guid Id { get; set; }
        public string? No { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? StorageAgreementNo { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerIdNumber { get; set; }
        public int OwnerType { get; set; }
        public string? OwnerRepName { get; set; }
        public string? OwnerRepIdNumber { get; set; }
        public string? CustomsProcedure { get; set; }
        public List<ConsolidateRequestOwnerDto> CargoOwner { get; set; } = [];
        public List<ConsolidateRequestOwnerRepDto> CargoOwnerRep { get; set; } = [];
        public List<ConsolidateRequestGeneralCargoDto> GeneralCargoList { get; set; } = [];
        public List<ConsolidateRequestBulkDto> BulkList { get; set; } = [];
        public List<ConsolidateRequestContainerDto> ContainerList { get; set; } = [];
    }
}
