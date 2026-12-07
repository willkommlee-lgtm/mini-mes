namespace MiniMes.Domain.Common;

/// <summary>
/// Base class for every entity. Carries the audit fields and the soft-delete flag.
/// All timestamps are stored in UTC.
/// </summary>
public abstract class AuditableEntity
{
    public DateTime CreatedAt { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    /// <summary>Records are never physically deleted; this flag hides them instead.</summary>
    public bool IsDeleted { get; set; }
}
