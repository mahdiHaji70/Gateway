namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas
{
    public class SendThroughTransportExitDeliveryToIpasRequest
    {
        public Guid StoreExitDocumentId { get; set; }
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

    public class ThroughTransportExitDeliveryGeneralCargo
    {
        public string HsCode { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string BrandName { get; set; } = null!;
        public string PackageTypeCode { get; set; } = null!;
        public string PackageType { get; set; } = null!;
        public decimal PackageQuantity { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public bool IsNonPalletized { get; set; }
        public bool IsDamaged { get; set; }
        public bool IsDangerous { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Length { get; set; }
        public bool IsVoluminous { get; set; }
        public bool IsHeavy { get; set; }
        public bool NoBrandName { get; set; }
        public bool DangerousNotNoticed { get; set; }
        public string? Remark { get; set; }
        public ThroughTransportExitDeliveryDangerousSpecification DangerousSpecification { get; set; } = new();
    }

    public class ThroughTransportExitDeliveryBulk
    {
        public string HsCode { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public bool IsDangerous { get; set; }
        public bool DangerousNotNoticed { get; set; }
        public string? Remark { get; set; }
        public ThroughTransportExitDeliveryDangerousSpecification DangerousSpecification { get; set; } = new();
    }

    public class ThroughTransportExitDeliveryDangerousSpecification
    {
        public string? DangerousCode { get; set; }
        public string? Classification { get; set; }
        public decimal? IgnitionTemperature { get; set; }
        public string? IgnitionTemperatureUnit { get; set; }
    }
}
