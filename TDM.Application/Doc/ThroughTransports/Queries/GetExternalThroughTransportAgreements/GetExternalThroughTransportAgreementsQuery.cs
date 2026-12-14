using MediatR;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Doc.ThroughTransports.Queries.GetExternalThroughTransportAgreements
{
    public record GetExternalThroughTransportAgreementsQuery(string TerminalCode, string? Search = null)
        : IRequest<List<ThroughTransportDto>>;
}
