using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;
using TDM.Domain.Entities;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreReceiptHeadRepository:IRepository<StoreReceiptHead>
    {
        Task<List<StoreReceiptHead>> GetForChangeOwnerAsync(
            string terminalCode, IEnumerable<string> receiptNos, CancellationToken cancellationToken = default);
        Task<List<StoreReceiptHead>> GetForConsolidationAsync(
            string terminalCode, IEnumerable<string> receiptNos, CancellationToken cancellationToken = default);
        Task<StoreReceiptHead?> GetForSplitAsync(
            string terminalCode, string receiptNo, CancellationToken cancellationToken = default);
        Task<bool> ExistsByRequestIdAsync(Guid requestId, string terminalCode, CancellationToken cancellationToken = default);
        Task<StoreReceiptHead?> GetForRevisionSubmissionAsync(Guid id, CancellationToken cancellationToken = default);
        Task<StoreReceiptHead?> GetForRevisionAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<StoreReceiptHead>> GetParentsAsync(
            string terminalCode, IEnumerable<string> receiptNos,
            CancellationToken cancellationToken = default);
        Task<bool> ExistsByIpasStoreReceiptNoAsync(string ipasStoreReceiptNo, CancellationToken cancellationToken = default);
        Task<PagedResult<StoreReceiptHead>?> GetPagedFilteredAsync(
            int pageNumber, int pageSize, string? search, DateTime? dateFrom, DateTime? dateTo,
            Guid? consigneeId, Guid? consigneeRepId, Guid? trafficId, Guid? cargoTypeId, string? arrivalTypeCode);
        Task<PagedResult<StoreExitReceiptLookupDto>> GetForStoreExitLookupAsync(
            string terminalCode,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);
        Task<StoreReceiptHead?> GetForAllocationAsync(Guid id);
    }
}
