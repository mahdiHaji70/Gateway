using ExternalIntegration.Service.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExternalIntegration.Service.Infrastructure.Persistence.Configurations
{
    public class SplitRequestConfiguration : IEntityTypeConfiguration<SplitRequest>
    {
        public void Configure(EntityTypeBuilder<SplitRequest> builder)
        {
            builder.ToTable("SplitRequests", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(x => x.TerminalCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.IsApproved).HasDefaultValue(false);
            builder.HasIndex(x => new { x.TerminalCode, x.RequestId }).IsUnique()
                .HasDatabaseName("UQ_SplitRequests_TerminalCode_RequestId");
            builder.HasIndex(x => new { x.TerminalCode, x.Date });
            builder.Property(x => x.Owner).HasColumnType("nvarchar(max)");
            builder.Property(x => x.OwnerRep).HasColumnType("nvarchar(max)");
            builder.Property(x => x.Items).HasColumnType("nvarchar(max)").HasDefaultValue("[]").IsRequired();
        }
    }
}
