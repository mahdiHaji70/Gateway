using TDM.Application.Common.Models;
using TDM.Domain.Entities;

namespace TDM.Application.Common.Interfaces
{
    public interface ITransportTypeRepository : IRepository<TransportType>
    {
        Task<PagedResult<TransportType>?> GetPagedAsync(int pageNumber, int pageSize, string? search);
    }
}
