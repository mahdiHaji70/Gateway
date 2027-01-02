using ExternalIntegration.Service.Application.Abstractions;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Persistence.Context;
using ExternalIntegration.Service.Sync.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace ExternalIntegration.Service.Infrastructure.Persistence.Repositories
{
    public class StoreReceiptRepository : Repository<StoreReceipt>, IStoreReceiptRepository
    {
        protected readonly DbSet<StoreReceipt> _storeReceiptDbSet;
        protected readonly DbSet<IssueRequest> _issueRequestDbSet;

        public StoreReceiptRepository(GatewayDbContext context) : base(context)
        {
            _storeReceiptDbSet = _context.Set<StoreReceipt>();
            _issueRequestDbSet = _context.Set<IssueRequest>();
        }

        public override async Task<List<StoreReceipt>> FilterUnpersistedAsync<TId>(
            IEnumerable<StoreReceipt> entities,
            Func<StoreReceipt, TId> idSelector,
            Expression<Func<StoreReceipt, TId>> dbIdSelector)
        {
            var incoming = entities.GroupBy(x => x.Id)
                .Select(x => x.OrderByDescending(item => item.LastRevisedAt).First()).ToList();
            if (incoming.Count == 0)
                return new List<StoreReceipt>();

            var ids = incoming.Select(x => x.Id).ToList();
            var existing = await _storeReceiptDbSet.Include(x => x.ManifestItemLinks)
                .Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
            var newData = new List<StoreReceipt>();
            foreach (var item in incoming)
            {
                if (!existing.TryGetValue(item.Id, out var record))
                {
                    newData.Add(item);
                    continue;
                }
                if (!item.LastRevisedAt.HasValue ||
                    (record.LastRevisedAt.HasValue && item.LastRevisedAt <= record.LastRevisedAt))
                    continue;

                item.IsIssued = record.IsIssued;
                _context.Entry(record).CurrentValues.SetValues(item);

                var incomingBillOfLadingIds = item.ManifestItemLinks.Select(x => x.BillOfLadingId).ToHashSet();
                foreach (var link in record.ManifestItemLinks
                    .Where(x => !incomingBillOfLadingIds.Contains(x.BillOfLadingId)).ToList())
                    record.ManifestItemLinks.Remove(link);

                var existingBillOfLadingIds = record.ManifestItemLinks.Select(x => x.BillOfLadingId).ToHashSet();
                foreach (var billOfLadingId in incomingBillOfLadingIds.Except(existingBillOfLadingIds))
                    record.ManifestItemLinks.Add(new StoreReceiptManifestItem
                    {
                        StoreReceiptId = record.Id,
                        BillOfLadingId = billOfLadingId
                    });
            }
            return newData;
        }

        public Task<List<StoreReceipt>> GetByRequestIdAsync(
            Guid requestId, string terminalCode, CancellationToken cancellationToken = default)
        {
            return _storeReceiptDbSet.AsNoTracking()
                .Where(x => x.RequestId == requestId && x.TerminalCode == terminalCode)
                .OrderBy(x => x.Date)
                .ThenBy(x => x.No)
                .ToListAsync(cancellationToken);
        }

        public async Task<DateTime> GetLastDateAsync(string terminalCode)
        {
            return await _storeReceiptDbSet
                .Where(x => x.TerminalCode == terminalCode)
                .OrderByDescending(x => x.Date).Select(x => x.Date).FirstOrDefaultAsync();
        }
        public async Task<List<StoreReceipt>> GetByStorageAgreementNoAsync(string storageAgreementNo)
        {
            var query = from issueRequest in _issueRequestDbSet
                        join storeReceipt in _storeReceiptDbSet
                        on issueRequest.RequestId equals storeReceipt.RequestId
                        where issueRequest.StorageAgreementNo == storageAgreementNo
                        select storeReceipt;

             return await  query.ToListAsync();
        }

        public async Task<List<StoreReceipt>> GetStoreReceiptByBillOfLadingIdAsync(
            Guid billOfLadingId,
            CancellationToken cancellationToken = default)
        {
            return await _storeReceiptDbSet
                .AsNoTracking()
                .Where(storeReceipt =>
                    !storeReceipt.IsIssued &&
                    (storeReceipt.RequestId == null || storeReceipt.RequestId == Guid.Empty) &&
                    storeReceipt.ManifestItemLinks.Any(item => item.BillOfLadingId == billOfLadingId))
                .ToListAsync(cancellationToken);
        }

        public async Task<StoreReceipt> GetByNoAsync(string no)
        {
            return await _storeReceiptDbSet
                        .AsNoTracking()
                       .FirstOrDefaultAsync(t => t.No == no);

        }
    }    
}
