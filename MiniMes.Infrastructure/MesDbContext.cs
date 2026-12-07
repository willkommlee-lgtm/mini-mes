using Microsoft.EntityFrameworkCore;
using MiniMes.Domain.Entities;

namespace MiniMes.Infrastructure;

public class MesDbContext(DbContextOptions<MesDbContext> options) : DbContext(options)
{
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Each entity is configured in its own IEntityTypeConfiguration class under Configurations/.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MesDbContext).Assembly);
    }
}
