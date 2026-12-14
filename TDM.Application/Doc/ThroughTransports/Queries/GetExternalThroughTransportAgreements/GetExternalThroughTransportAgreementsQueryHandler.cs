using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Doc.ThroughTransports.Queries.GetExternalThroughTransportAgreements
{
    public class GetExternalThroughTransportAgreementsQueryHandler
        : IRequestHandler<GetExternalThroughTransportAgreementsQuery, List<ThroughTransportDto>>
    {
        private readonly IThroughTransportExternalService _externalService;

        public GetExternalThroughTransportAgreementsQueryHandler(IThroughTransportExternalService externalService)
        {
            _externalService = externalService;
        }

        public Task<List<ThroughTransportDto>> Handle(
            GetExternalThroughTransportAgreementsQuery request, CancellationToken cancellationToken)
        {
            return _externalService.GetThroughTransportAgreementNumbers(request.TerminalCode, request.Search, cancellationToken);
        }
    }
}
