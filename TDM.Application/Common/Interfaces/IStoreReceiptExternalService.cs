using TDM.Application.Doc.StoreReceipts.Commands.SendVesselLoadingToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Doc.StoreReceipts.DTOs;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceiptByStorageAgreementNo;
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
              
       Task<SendVesselLoadingToIpasResponse> SendVesselLoadingToIpas(
           SendVesselLoadingToIpasRequest request, CancellationToken cancellationToken = default);
       Task<SendSeaExitDeliveryToIpasResponse> SendSeaExitDeliveryToIpas(
           SendSeaExitDeliveryToIpasRequest request,
           CancellationToken cancellationToken = default);
        
       Task<SendThroughTransportExitDeliveryToIpasResponse> SendThroughTransportExitDeliveryToIpas(
           SendThroughTransportExitDeliveryToIpasRequest request, CancellationToken cancellationToken = default);

       Task<SendIpasStoreAllocationResponse> SendIpasStoreAllocation(SendIpasStoreAllocationRequest request, CancellationToken cancellationToken = default);
        }
}
