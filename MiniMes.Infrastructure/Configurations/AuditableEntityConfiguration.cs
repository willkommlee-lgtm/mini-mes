using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniMes.Domain.Common;

namespace MiniMes.Infrastructure.Configurations;

/// <summary>
/// Shared configuration for every entity: audit columns and the soft-delete filter.
/// Entity configurations derive from this and override <see cref="ConfigureEntity"/>.
/// </summary>
public abstract class AuditableEntityConfiguration<T> : IEntityTypeConfiguration<T>
    where T : AuditableEntity
{
    public const int UserNameMaxLength = 50;

    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(e => e.CreatedBy).HasMaxLength(UserNameMaxLength).IsRequired();
        builder.Property(e => e.UpdatedBy).HasMaxLength(UserNameMaxLength);

        builder.HasQueryFilter(e => !e.IsDeleted);

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
}
