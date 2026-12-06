using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.TallyQuantityVariances.DTOs;

namespace TDM.Application.Doc.TallyQuantityVariances.Queries.GetTallyQuantityVarianceByVoyageId
{
    public class GetTallyQuantityVarianceByVoyageIdQueryHandler
        : IRequestHandler<GetTallyQuantityVarianceByVoyageIdQuery, IEnumerable<TallyQuantityVarianceDto>>
    {
        private readonly IVoyageRepository _voyageRepository;
        private readonly ITallyQuantityVarianceExternalService _externalService;

        public GetTallyQuantityVarianceByVoyageIdQueryHandler(
            IVoyageRepository voyageRepository,
            ITallyQuantityVarianceExternalService externalService)
        {
            _voyageRepository = voyageRepository;
            _externalService = externalService;
        }

        public async Task<IEnumerable<TallyQuantityVarianceDto>> Handle(
            GetTallyQuantityVarianceByVoyageIdQuery request,
            CancellationToken cancellationToken)
        {
            var voyage = await _voyageRepository.GetAsync(request.VoyageId);
            if (voyage == null)
                throw new Exception("Voyage was not found in TDM.");
            if (!voyage.IpasVoyageId.HasValue || voyage.IpasVoyageId == Guid.Empty)
                throw new Exception("The voyage has no valid IPAS voyage ID.");

            return await _externalService.GetTallyQuantityVariance(
                voyage.IpasVoyageId.Value, cancellationToken);
        }
    }
}
