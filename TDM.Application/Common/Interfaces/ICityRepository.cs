using TDM.Application.Common.Models;
using TDM.Domain.Entities;

namespace TDM.Application.Common.Interfaces
{
    public interface ICityRepository : IRepository<City>
    {
        Task<PagedResult<City>?> GetPagedAsync(int pageNumber, int pageSize, string? search);
        Task<City?> GetByCodeAndCountryAsync(string code, Guid countryId, CancellationToken cancellationToken);
    }
}
