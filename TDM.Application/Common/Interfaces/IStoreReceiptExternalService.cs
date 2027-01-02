using TDM.Application.Doc.StoreReceipts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceiptByStorageAgreementNo;
using TDM.Application.Doc.StoreReceipts.Commands.SendIpasStoreAllocation;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreReceiptExternalService
    {
        Task<List<StoreReceiptHeadDto>> GetStoreReceiptsByRequestId(
            Guid requestId, string terminalCode, CancellationToken cancellationToken = default);
        Task<bool> ConfirmWarehouseReceiptRequest(
            WarehouseReceiptRequestConfirmationDto dto, CancellationToken cancellationToken = default);
        Task<List<SplitRequestDto>> GetSplitRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default);
        Task<List<ConsolidateRequestDto>> GetConsolidateRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default);
        Task<List<ChangeOwnerRequestDto>> GetChangeOwnerRequests(
            string terminalCode, bool isApproved = false, CancellationToken cancellationToken = default);
        Task<Guid> SendStoreReceiptDimensionsRevisionToIpas(StoreReceiptDimensionsRevisionDto dto, CancellationToken cancellationToken = default);
        Task<Guid> SendStoreReceiptRevisionToIpas(StoreReceiptRevisionDto dto, CancellationToken cancellationToken = default);
        Task<List<StoreReceiptHeadDto>> GetStoreReceipts(
            string ipasDeclarationNo,
            CancellationToken cancellationToken = default);

        Task<List<StoreReceiptHeadDto>> GetStoreReceiptByBillOfLadingId(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default);
              
       Task<SendIpasStoreAllocationResponse> SendIpasStoreAllocation(SendIpasStoreAllocationRequest request, CancellationToken cancellationToken = default);
        }
}
