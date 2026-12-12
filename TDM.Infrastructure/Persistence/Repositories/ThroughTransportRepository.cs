using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class ThroughTransportRepository : Repository<ThroughTransport>, IThroughTransportRepository
    {
        public ThroughTransportRepository(TDMDbContext context) : base(context) { }

        public Task<bool> ExistsAsync(string terminalCode, Guid ipasThroughTransportId, string no, CancellationToken cancellationToken)
            => _dbSet.AnyAsync(x => x.TerminalCode == terminalCode &&
                (x.IpasThroughTransportId == ipasThroughTransportId || x.No == no), cancellationToken);
    }
}
