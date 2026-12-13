using TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas;

namespace TDM.Application.Common.Interfaces
{
    public interface IThroughTransportDischargeExternalService
    {
        Task<List<SendThroughTransportDischargeToIpasResponse>> SendThroughTransportDischargeToIpas(
            List<SendThroughTransportDischargeToIpasRequest> requests, CancellationToken cancellationToken = default);
    }
}
