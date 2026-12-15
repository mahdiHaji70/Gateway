using TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion;
using TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion;
using System.Globalization;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.Voyages.DTOs;
using TDM.Infrastructure.Integrations.Helpers;
using TDM.Infrastructure.Integrations.Mapper;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Client
{
    public class VoyageExternalService : IVoyageExternalService
    {
        private readonly IRequestExecutor _requestExecutor;

        public VoyageExternalService(IRequestExecutor requestExecutor)
        {
            _requestExecutor = requestExecutor;
        }

        public async Task<bool> SendVoyageDischargingCompletion(SendVoyageDischargingCompletionRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.PostAsync<bool>(
                "PMO", "SendVoyageDischargingCompletion", request, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "SendVoyageDischargingCompletion");
            return response.Data;
        }

        public async Task<bool> SendVoyageLoadingCompletion(SendVoyageLoadingCompletionRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.PostAsync<bool>(
                "PMO", "SendVoyageLoadingCompletion", request, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "SendVoyageLoadingCompletion");
            return response.Data;
        }

        public async Task<List<VoyageSyncDto>> GetVoyagesFromDate(DateTime lastDate, CancellationToken cancellationToken = default)
        {
            var response = await _requestExecutor.GetAsync<List<VoyageSyncResponseDto>>(
                "TDM", "GetVoyagesFromDate",
                new { lastDate = lastDate.ToString("O", CultureInfo.InvariantCulture) }, cancellationToken);

            ExternalResponseHelper.EnsureSuccess(response, "GetVoyagesFromDate");
            return (response.Data ?? []).Select(VoyageSyncMapper.Map).ToList();
        }
    }
}
