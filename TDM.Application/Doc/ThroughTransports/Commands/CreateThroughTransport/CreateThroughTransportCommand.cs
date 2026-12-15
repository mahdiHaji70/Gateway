using MediatR;

namespace TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport
{
    public class CreateThroughTransportCommand : IRequest<Guid>
    {
        public Guid? ManifestItemId { get; set; }
        public Guid? DeclarationId { get; set; }
        public string TerminalCode { get; set; } = string.Empty;
        public Guid IpasThroughTransportId { get; set; }
        public string No { get; set; } = string.Empty;
        public Guid CargoTypeId { get; set; }
        public string CargoOwnerNationalId { get; set; } = string.Empty;
        public string? CargoOwnerRepNationalId { get; set; }
        public string ArrivalTypeCode { get; set; } = string.Empty;
        public string Port { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string CustomsProcedureCode { get; set; } = string.Empty;
        public string CustomsProcedure { get; set; } = string.Empty;
        public string? CountryOriginCode { get; set; }
        public string? CityOriginCode { get; set; }
        public string? CountryDestinationCode { get; set; }
        public string VoyageNoticeNo { get; set; } = string.Empty;
        public string ArrivalVoyageNo { get; set; } = string.Empty;
        public string VoyageShippingAgentNationalId { get; set; } = string.Empty;
        public List<CreateThroughTransportGoodCommand> ThroughTransportGoods { get; set; } = [];
        public List<CreateThroughTransportContainerCommand> ThroughTransportContainers { get; set; } = [];
    }

    public class CreateThroughTransportGoodCommand
    {
        public Guid? BillOfLadingId { get; set; }
        public string HSCode { get; set; } = string.Empty;
        public string PackageCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal Volume { get; set; }
        public decimal PackageQuantity { get; set; }
    }

    public class CreateThroughTransportContainerCommand
    {
        public Guid? BillOfLadingId { get; set; }
        public string ContainerNo { get; set; } = string.Empty;
        public string ContainerTypeAndSizeCode { get; set; } = string.Empty;
        public List<CreateThroughTransportContainerGoodCommand> ThroughTransportContainerGoods { get; set; } = [];
    }

    public class CreateThroughTransportContainerGoodCommand
    {
        public string HSCode { get; set; } = string.Empty;
        public string PackageCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public decimal PackageQuantity { get; set; }
    }
}
