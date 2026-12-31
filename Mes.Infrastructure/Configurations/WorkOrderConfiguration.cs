using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mes.Domain.Entities;
using Mes.Infrastructure.Seed;

namespace Mes.Infrastructure.Configurations;

public class WorkOrderConfiguration : AuditableEntityConfiguration<WorkOrder>
{
    protected override void ConfigureEntity(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.ToTable("WorkOrders");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.WorkOrderNo).HasMaxLength(30).IsRequired();
        builder.HasIndex(w => w.WorkOrderNo).IsUnique();

        // Plain strings until the Master Data module lands; then they become foreign keys.
        builder.Property(w => w.ItemCode).HasMaxLength(30).IsRequired();
        builder.Property(w => w.EquipmentCode).HasMaxLength(30);

        builder.Property(w => w.PlannedQty).HasPrecision(18, 3);

        // Stored as text so the table is readable when queried directly.
        builder.Property(w => w.Status).HasConversion<string>().HasMaxLength(20);

        // Defaults for Priority and Status are set in the entity, not as database
        // defaults, to avoid EF's sentinel-value warning.

        // Maps to PostgreSQL's built-in xmin system column, so no extra column is created.
        builder.Property(w => w.RowVersion).IsRowVersion();

        builder.HasData(WorkOrderSeed.Data);
    }
}
