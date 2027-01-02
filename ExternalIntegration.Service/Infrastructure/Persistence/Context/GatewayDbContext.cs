using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Logging.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExternalIntegration.Service.Infrastructure.Persistence.Context
{
    public class GatewayDbContext : DbContext
    {
        public GatewayDbContext(DbContextOptions<GatewayDbContext> options)
        : base(options)
        {
        }

        public DbSet<Terminal> Terminals => Set<Terminal>();
        public DbSet<GoodwayBill> GoodwayBills => Set<GoodwayBill>();
        public DbSet<DischargePermit> DischargePermits => Set<DischargePermit>();
        public DbSet<ChangeOwnerRequest> ChangeOwnerRequests => Set<ChangeOwnerRequest>();
        public DbSet<ConsolidateRequest> ConsolidateRequests => Set<ConsolidateRequest>();
        public DbSet<SplitRequest> SplitRequests => Set<SplitRequest>();
        public DbSet<IssueRequest> IssueRequests => Set<IssueRequest>();
        public DbSet<Voyage> Voyages => Set<Voyage>();
        public DbSet<StoreReceipt> StoreReceipts => Set<StoreReceipt>();
        public DbSet<StoreReceiptManifestItem> StoreReceiptManifestItems => Set<StoreReceiptManifestItem>();
        public DbSet<PMOLog> IntegrationLogs => Set<PMOLog>();
        public DbSet<TallyQuantityVariance> TallyQuantityVariances => Set<TallyQuantityVariance>();
        public DbSet<ThroughTransport> ThroughTransports => Set<ThroughTransport>();
        public DbSet<Manifest> Manifests => Set<Manifest>();
        public DbSet<VesselLoadingList> VesselLoadingLists => Set<VesselLoadingList>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GatewayDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
