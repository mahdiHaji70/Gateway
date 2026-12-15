using TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion;
using TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion;
using TDM.Application.Doc.Voyages.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface IVoyageExternalService
    {
        Task<bool> SendVoyageDischargingCompletion(SendVoyageDischargingCompletionRequest request, CancellationToken cancellationToken = default);
        Task<bool> SendVoyageLoadingCompletion(SendVoyageLoadingCompletionRequest request, CancellationToken cancellationToken = default);
        Task<List<VoyageSyncDto>> GetVoyagesFromDate(DateTime lastDate, CancellationToken cancellationToken = default);
    }
}
