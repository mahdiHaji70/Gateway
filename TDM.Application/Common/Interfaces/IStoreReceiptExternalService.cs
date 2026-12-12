using TDM.Application.Doc.StoreReceipts.Commands.SendIpasStoreAllocation;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreReceiptExternalService
    {
        Task<List<StoreReceiptHeadDto>> GetStoreReceipts(
            string ipasDeclarationNo,
            CancellationToken cancellationToken = default);

        Task<List<StoreReceiptHeadDto>> GetStoreReceiptByBillOfLadingId(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default);

        Task<SendIpasStoreAllocationResponse> SendIpasStoreAllocation(
            SendIpasStoreAllocationRequest request,
            CancellationToken cancellationToken = default);
    }
}
