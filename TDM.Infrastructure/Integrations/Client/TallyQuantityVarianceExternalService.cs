using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.TallyQuantityVariances.DTOs;
using TDM.Infrastructure.Integrations.Helpers;
using TDM.Infrastructure.Integrations.Mapper;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Client
{
    public class TallyQuantityVarianceExternalService : ITallyQuantityVarianceExternalService
    {
        private readonly IRequestExecutor _requestExecutor;

        public TallyQuantityVarianceExternalService(IRequestExecutor requestExecutor)
        {
            _requestExecutor = requestExecutor;
        }

        public async Task<IEnumerable<TallyQuantityVarianceDto>> GetTallyQuantityVariance(
            Guid voyageId,
            CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<TallyQuantityVarianceResponse>>(
                "TDM", "GetTallyQuantityVariance", new { voyageId }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetTallyQuantityVariance");
            return (response.Data ?? new List<TallyQuantityVarianceResponse>())
                .Select(TallyQuantityVarianceMapper.Map).ToList();
        }
    }
}
