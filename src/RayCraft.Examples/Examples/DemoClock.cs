namespace RayCraft.Examples.Examples;

public sealed class DemoClock : TimeProvider
{
    private static DateTimeOffset? _fixed;

    public static DemoClock Instance { get; } = new();

    public static bool IsFixed => _fixed is not null;

    public static string FixedText => _fixed is { } value ? value.ToString("s", global::System.Globalization.CultureInfo.InvariantCulture) : string.Empty;

    public static void Fix(DateTime? local) => _fixed = local is null ? null : new DateTimeOffset(DateTime.SpecifyKind(local.Value, DateTimeKind.Utc));

    public override TimeZoneInfo LocalTimeZone => _fixed is null ? base.LocalTimeZone : TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => _fixed ?? base.GetUtcNow();
}
