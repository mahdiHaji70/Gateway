using MediatR;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportSeaThroughTransport
{
    public class ImportSeaThroughTransportCommand : IRequest<ImportSeaThroughTransportResult>
    {
        public Guid IpasThroughTransportId { get; set; }
    }
}
