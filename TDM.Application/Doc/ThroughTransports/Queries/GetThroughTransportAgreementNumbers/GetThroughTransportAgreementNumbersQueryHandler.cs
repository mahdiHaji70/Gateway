using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Application.Doc.ThroughTransports.Queries.GetThroughTransportAgreementNumbers
{
    public class GetThroughTransportAgreementNumbersQueryHandler
        : IRequestHandler<GetThroughTransportAgreementNumbersQuery, List<ThroughTransportAgreementNumberDto>>
    {
        private readonly IThroughTransportExternalService _externalService;
        private readonly IThroughTransportRepository _repository;

        public GetThroughTransportAgreementNumbersQueryHandler(
            IThroughTransportExternalService externalService, IThroughTransportRepository repository)
        {
            _externalService = externalService;
            _repository = repository;
        }

        public async Task<List<ThroughTransportAgreementNumberDto>> Handle(
            GetThroughTransportAgreementNumbersQuery request, CancellationToken cancellationToken)
        {
            var agreements = await _externalService.GetThroughTransportAgreementNumbers(
                request.TerminalCode, request.Search, cancellationToken);
            if (agreements.Count == 0)
                return [];

            var existing = await _repository.GetExistingAgreementsAsync(request.TerminalCode,
                agreements.Select(x => x.Id).ToList(), agreements.Select(x => x.No).ToList(), cancellationToken);
            var existingIds = existing.Select(x => x.Id).ToHashSet();
            var existingNumbers = existing.Select(x => x.No).ToHashSet(StringComparer.OrdinalIgnoreCase);

            return agreements.Where(x => !existingIds.Contains(x.Id) && !existingNumbers.Contains(x.No))
                .Select(x => new ThroughTransportAgreementNumberDto { Id = x.Id, No = x.No }).ToList();
        }
    }
}
