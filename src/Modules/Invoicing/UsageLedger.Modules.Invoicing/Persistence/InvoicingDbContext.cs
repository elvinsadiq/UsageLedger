using Microsoft.EntityFrameworkCore;

namespace UsageLedger.Modules.Invoicing.Persistence;

internal sealed class InvoicingDbContext(DbContextOptions<InvoicingDbContext> options) : DbContext(options)
{
    public DbSet<TariffRecord> Tariffs => Set<TariffRecord>();

    public DbSet<InvoiceRecord> Invoices => Set<InvoiceRecord>();

    public DbSet<InvoiceLineRecord> InvoiceLines => Set<InvoiceLineRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TariffRecord>(builder =>
        {
            builder.ToTable("invoicing_tariffs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MetricCode).HasMaxLength(64).IsRequired();
            builder.Property(x => x.UnitPriceMinorUnits).IsRequired();
            builder.Property(x => x.UnitSize).IsRequired();
            builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            builder.Property(x => x.UpdatedAtUtc).IsRequired();

            builder.HasIndex(x => x.MetricCode)
                .IsUnique()
                .HasDatabaseName("IX_invoicing_tariffs_metric_code");
        });

        modelBuilder.Entity<InvoiceRecord>(builder =>
        {
            builder.ToTable("invoicing_invoices");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TenantId).HasMaxLength(64).IsRequired();
            builder.Property(x => x.PeriodStartUtc).IsRequired();
            builder.Property(x => x.PeriodEndUtc).IsRequired();
            builder.Property(x => x.PeriodStartUtcTicks).IsRequired();
            builder.Property(x => x.PeriodEndUtcTicks).IsRequired();
            builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.TotalAmountMinorUnits).IsRequired();
            builder.Property(x => x.CreatedAtUtc).IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.CreatedAtUtc })
                .HasDatabaseName("IX_invoicing_invoices_tenant_created_at");

            builder.HasIndex(x => new { x.TenantId, x.PeriodStartUtcTicks, x.PeriodEndUtcTicks })
                .IsUnique()
                .HasFilter($"Status <> {(int)InvoiceStatus.Void}")
                .HasDatabaseName("IX_invoicing_invoices_tenant_period_active");

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InvoiceLineRecord>(builder =>
        {
            builder.ToTable("invoicing_invoice_lines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.InvoiceId).IsRequired();
            builder.Property(x => x.MetricCode).HasMaxLength(64).IsRequired();
            builder.Property(x => x.TotalQuantity).IsRequired();
            builder.Property(x => x.UnitSize).IsRequired();
            builder.Property(x => x.UnitPriceMinorUnits).IsRequired();
            builder.Property(x => x.LineAmountMinorUnits).IsRequired();

            builder.HasIndex(x => x.InvoiceId)
                .HasDatabaseName("IX_invoicing_invoice_lines_invoice_id");
        });
    }
}
