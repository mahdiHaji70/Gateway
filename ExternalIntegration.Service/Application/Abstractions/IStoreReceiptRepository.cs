using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Sync.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIntegration.Service.Application.Abstractions
{

    public interface IStoreReceiptRepository : IRepository<StoreReceipt>
    {
      
        Task<List<StoreReceipt>> GetByRequestIdAsync(
            Guid requestId, string terminalCode, CancellationToken cancellationToken = default);
        Task<DateTime> GetLastDateAsync(string terminalCode);
        Task<List<StoreReceipt>> GetByStorageAgreementNoAsync(string storageAgreementNo);
        Task<List<StoreReceipt>> GetStoreReceiptByBillOfLadingIdAsync(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default);
        Task<StoreReceipt> GetByNoAsync(string no);
    }
}
