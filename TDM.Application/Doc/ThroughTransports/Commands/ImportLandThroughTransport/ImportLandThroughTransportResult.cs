namespace TDM.Application.Doc.ThroughTransports.Commands.ImportLandThroughTransport
{
    public class ImportLandThroughTransportResult
    {
        public Guid ThroughTransportId { get; set; }
        public Guid DeclarationId { get; set; }
        public string DeclarationNumber { get; set; } = string.Empty;
    }
}
