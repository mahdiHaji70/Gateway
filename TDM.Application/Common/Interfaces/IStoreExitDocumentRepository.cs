using TDM.Domain.Entities;
using TDM.Application.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Common.Interfaces
{
    public interface IStoreExitDocumentRepository : IRepository<StoreExitDocument>
    {
        Task<PagedResult<StoreExitDocument>> GetPagedForTerminalAsync(
            int pageNumber,
            int pageSize,
            string terminalCode,
            string? search,
            DateTime? dateFrom,
            DateTime? dateTo,
            Guid? storeReceiptId,
            Guid? stateId,
            CancellationToken cancellationToken = default);
        Task<StoreExitDocumentDto?> GetByIdForTerminalAsync(
            Guid id,
            string terminalCode,
            CancellationToken cancellationToken = default);
        Task<StoreExitDocument?> GetForValidationAsync(Guid id, CancellationToken cancellationToken = default);
        Task<StoreExitDocument?> GetForVesselLoadingAsync(Guid id, CancellationToken cancellationToken = default);
        Task<StoreExitDocument?> GetForSeaDeliveryAsync(Guid id, CancellationToken cancellationToken = default);
        Task<StoreExitDocument?> GetForThroughTransportDeliveryAsync(Guid id, CancellationToken cancellationToken = default);
        Task<StoreExitDocument?> GetForLandDeliveryAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Guid?> GetStateIdByCodeAsync(string code, CancellationToken cancellationToken = default);
    }
}
