using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MiniMes.Infrastructure.Conventions;

/// <summary>
/// All DateTime values are stored in UTC. SQL Server's datetime2 keeps no kind, so values
/// read back would be <see cref="DateTimeKind.Unspecified"/> and serialize without a "Z".
/// This converter marks them as UTC on the way out and normalises local times on the way in.
/// </summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
