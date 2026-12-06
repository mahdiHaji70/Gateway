using TDM.Application.Doc.TallyQuantityVariances.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface ITallyQuantityVarianceExternalService
    {
        Task<bool> ConfirmTallyQuantityVariance(
            Guid id, string terminalCode, CancellationToken cancellationToken = default);

        Task<IEnumerable<TallyQuantityVarianceDto>> GetTallyQuantityVariance(
            Guid voyageId, CancellationToken cancellationToken = default);
    }
}
