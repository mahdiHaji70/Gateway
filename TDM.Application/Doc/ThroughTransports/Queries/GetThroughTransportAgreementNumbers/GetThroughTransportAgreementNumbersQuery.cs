using MediatR;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Doc.ThroughTransports.Queries.GetThroughTransportAgreementNumbers
{
    public record GetThroughTransportAgreementNumbersQuery(string TerminalCode, string? Search = null)
        : IRequest<List<ThroughTransportAgreementNumberDto>>;
}
