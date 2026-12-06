using TDM.Application.Doc.TallyQuantityVariances.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface ITallyQuantityVarianceExternalService
    {
        Task<IEnumerable<TallyQuantityVarianceDto>> GetTallyQuantityVariance(
            Guid voyageId, CancellationToken cancellationToken = default);
    }
}
