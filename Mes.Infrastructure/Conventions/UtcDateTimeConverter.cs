using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Mes.Infrastructure.Conventions;

/// <summary>
/// All DateTime values are stored in UTC. PostgreSQL's "timestamp with time zone" only
/// accepts UTC values, so local times are converted on the way in. Values are marked as
/// UTC on the way out, so they always serialize with a "Z".
/// </summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
