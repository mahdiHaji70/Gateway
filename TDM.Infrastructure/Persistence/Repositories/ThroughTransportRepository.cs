using Microsoft.EntityFrameworkCore;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Application.Doc.ThroughTransports.DTOs;

namespace TDM.Infrastructure.Persistence.Repositories
{
    public class ThroughTransportRepository : Repository<ThroughTransport>, IThroughTransportRepository
    {
        public ThroughTransportRepository(TDMDbContext context) : base(context) { }

        public async Task<ThroughTransport?> GetByIpasIdAsync(
            string terminalCode, Guid ipasId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.TerminalCode == terminalCode
                    && x.IpasThroughTransportId == ipasId, cancellationToken);
        }

        public Task<List<ThroughTransportAgreementNumberDto>> GetExistingAgreementsAsync(
            string terminalCode, List<Guid> ipasIds, List<string> numbers, CancellationToken cancellationToken = default)
        {
            return _dbSet.AsNoTracking()
                .Where(x => x.TerminalCode == terminalCode
                    && (ipasIds.Contains(x.IpasThroughTransportId) || numbers.Contains(x.No)))
                .Select(x => new ThroughTransportAgreementNumberDto { Id = x.IpasThroughTransportId, No = x.No })
                .ToListAsync(cancellationToken);
        }

        public Task<bool> ExistsAsync(string terminalCode, Guid ipasThroughTransportId, string no, CancellationToken cancellationToken)
            => _dbSet.AnyAsync(x => x.TerminalCode == terminalCode &&
                (x.IpasThroughTransportId == ipasThroughTransportId || x.No == no), cancellationToken);
    }
}
