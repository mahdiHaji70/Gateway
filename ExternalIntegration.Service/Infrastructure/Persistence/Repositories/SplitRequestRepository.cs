using ExternalIntegration.Service.Application.Abstractions;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ExternalIntegration.Service.Infrastructure.Persistence.Repositories
{
    public class SplitRequestRepository : Repository<SplitRequest>, ISplitRequestRepository
    {
        public SplitRequestRepository(GatewayDbContext context) : base(context)
        {
        }

        public Task<List<SplitRequest>> GetByTerminalCodeAsync(
            string terminalCode, bool isApproved, CancellationToken cancellationToken = default)
        {
            return _dbSet.AsNoTracking()
                .Where(x => x.TerminalCode == terminalCode && x.IsApproved == isApproved)
                .OrderByDescending(x => x.Date)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateSplitRequestApprovalAsync(Guid requestId, string terminalCode, bool isApproved)
        {
            var record = await _dbSet.FirstOrDefaultAsync(x => x.RequestId == requestId && x.TerminalCode == terminalCode);
            if (record == null)
                throw new KeyNotFoundException("The request was not found for this terminal.");

            record.IsApproved = isApproved;
            _dbSet.Update(record);
        }

        public Task<SplitRequest?> GetByRequestIdAsync(Guid requestId, string terminalCode)
        {
            return _dbSet.FirstOrDefaultAsync(x => x.RequestId == requestId && x.TerminalCode == terminalCode);
        }

        public async Task<List<SplitRequest>> FilterUnpersistedAsync(IEnumerable<SplitRequest> requests, string terminalCode)
        {
            var received = requests.GroupBy(x => x.RequestId).Select(x => x.First()).ToList();
            if (received.Count == 0)
                return received;

            var requestIds = received.Select(x => x.RequestId).ToList();
            var existingIds = await _dbSet.AsNoTracking()
                .Where(x => x.TerminalCode == terminalCode && requestIds.Contains(x.RequestId))
                .Select(x => x.RequestId)
                .ToListAsync();
            var existing = existingIds.ToHashSet();
            return received.Where(x => !existing.Contains(x.RequestId)).ToList();
        }
    }
}
