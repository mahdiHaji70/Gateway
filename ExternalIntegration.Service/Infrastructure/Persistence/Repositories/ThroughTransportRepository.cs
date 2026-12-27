using ExternalIntegration.Service.Application.Abstractions;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExternalIntegration.Service.Infrastructure.Persistence.Repositories
{
    public class ThroughTransportRepository : Repository<ThroughTransport>, IThroughTransportRepository
    {
        public ThroughTransportRepository(GatewayDbContext context) : base(context) { }

        public async Task<ThroughTransport?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<List<ThroughTransport>> GetNumbersAsync(
            string terminalCode, string? search, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.AsNoTracking().Where(x => x.TerminalCode == terminalCode);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.No.Contains(term));
            }

            return await query.OrderBy(x => x.No)
                .ToListAsync(cancellationToken);
        }

        public async Task<DateTime> GetLastDateAsync(string terminalCode)
        {
            return await _dbSet.Where(x => x.TerminalCode == terminalCode)
                .OrderByDescending(x => x.Date).Select(x => x.Date).FirstOrDefaultAsync();
        }
    }
}
