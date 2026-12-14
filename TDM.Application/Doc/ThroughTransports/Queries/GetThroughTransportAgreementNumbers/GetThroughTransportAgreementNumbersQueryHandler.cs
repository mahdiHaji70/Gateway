using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Doc.ThroughTransports.Queries.GetThroughTransportAgreementNumbers
{
    public class GetThroughTransportAgreementNumbersQueryHandler
        : IRequestHandler<GetThroughTransportAgreementNumbersQuery, List<ThroughTransportDto>>
    {
        private readonly IThroughTransportExternalService _externalService;

        public GetThroughTransportAgreementNumbersQueryHandler(IThroughTransportExternalService externalService)
        {
            _externalService = externalService;
        }

        public Task<List<ThroughTransportDto>> Handle(
            GetThroughTransportAgreementNumbersQuery request, CancellationToken cancellationToken)
        {
            return _externalService.GetThroughTransportAgreementNumbers(request.TerminalCode, request.Search, cancellationToken);
        }
    }
}
