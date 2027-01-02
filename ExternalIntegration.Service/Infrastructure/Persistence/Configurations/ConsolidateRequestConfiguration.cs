using ExternalIntegration.Service.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExternalIntegration.Service.Infrastructure.Persistence.Configurations
{
    public class ConsolidateRequestConfiguration : IEntityTypeConfiguration<ConsolidateRequest>
    {
        public void Configure(EntityTypeBuilder<ConsolidateRequest> builder)
        {
            builder.ToTable("ConsolidateRequests", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(x => x.TerminalCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.IsApproved).HasDefaultValue(false);
            builder.HasIndex(x => new { x.TerminalCode, x.RequestId }).IsUnique()
                .HasDatabaseName("UQ_ConsolidateRequests_TerminalCode_RequestId");
            builder.HasIndex(x => new { x.TerminalCode, x.Date });
            builder.Property(x => x.Owner).HasColumnType("nvarchar(max)").HasDefaultValue("[]").IsRequired();
            builder.Property(x => x.OwnerRep).HasColumnType("nvarchar(max)").HasDefaultValue("[]").IsRequired();
            builder.Property(x => x.SourceWarehouseReceipts).HasColumnType("nvarchar(max)").HasDefaultValue("[]").IsRequired();
            builder.Property(x => x.DestinationWarehouseReceipts).HasColumnType("nvarchar(max)").HasDefaultValue("[]").IsRequired();
        }
    }
}
