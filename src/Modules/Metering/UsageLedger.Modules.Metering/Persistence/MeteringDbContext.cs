using Microsoft.EntityFrameworkCore;

namespace UsageLedger.Modules.Metering.Persistence;

internal sealed class MeteringDbContext(DbContextOptions<MeteringDbContext> options) : DbContext(options)
{
    public DbSet<UsageEventRecord> UsageEvents => Set<UsageEventRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsageEventRecord>(builder =>
        {
            builder.ToTable("metering_usage_events");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.IdempotencyKey).HasMaxLength(128).IsRequired();
            builder.Property(x => x.TenantId).HasMaxLength(64).IsRequired();
            builder.Property(x => x.MetricCode).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Quantity).IsRequired();
            builder.Property(x => x.OccurredAt).IsRequired();
            builder.Property(x => x.OccurredAtUtcTicks).IsRequired();
            builder.Property(x => x.RecordedAtUtc).IsRequired();

            builder.HasIndex(x => x.IdempotencyKey)
                .IsUnique()
                .HasDatabaseName("IX_metering_usage_events_idempotency_key");

            builder.HasIndex(x => new { x.TenantId, x.OccurredAtUtcTicks, x.MetricCode })
                .HasDatabaseName("IX_metering_usage_events_tenant_occurred_ticks_metric");
        });
    }
}
