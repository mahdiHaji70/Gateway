namespace TDM.Application.Doc.ThroughTransports.Commands.ImportSeaThroughTransport
{
    public class ImportSeaThroughTransportResult
    {
        public Guid ThroughTransportId { get; set; }
        public Guid VoyageId { get; set; }
        public Guid ManifestId { get; set; }
        public Guid ManifestItemId { get; set; }
    }
}
