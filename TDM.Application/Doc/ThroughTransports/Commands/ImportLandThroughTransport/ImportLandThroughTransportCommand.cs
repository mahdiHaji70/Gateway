using MediatR;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportLandThroughTransport
{
    public class ImportLandThroughTransportCommand : IRequest<ImportLandThroughTransportResult>
    {
        public Guid IpasThroughTransportId { get; set; }
    }
}
