namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class ChangeOwnerRequestReceiptDto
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
        public List<ChangeOwnerRequestOwnerDto> CargoOwner { get; set; } = [];
        public List<ChangeOwnerRequestOwnerRepDto> CargoOwnerRep { get; set; } = [];
        public List<ChangeOwnerRequestGeneralCargoDto> GeneralCargoList { get; set; } = [];
        public List<ChangeOwnerRequestBulkDto> BulkList { get; set; } = [];
        public List<ChangeOwnerRequestContainerDto> ContainerList { get; set; } = [];
    }
}
