using System.Globalization;
using System.Text.RegularExpressions;
using TaskCSharp.Core.Domain.Enums;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Date;

/// <summary>
/// Date/time strings in DB format ("yyyy-MM-dd HH:mm:ss") across time zones.
/// Mirrors Java: modules.shared.infrastructure.components.date.DateTimer
/// </summary>
public sealed class DateTimer
{
    public const string TZ_UTC = "UTC";
    public const string FORMAT_FULL_DT = DateFormatEnum.DATE_TIME;
    public const string FORMAT_ONLY_DATE = DateFormatEnum.DATE;
    private static readonly Regex DtPattern = new("^(\\d{4})-(\\d{2})-(\\d{2})(?: (\\d{2}):(\\d{2}):(\\d{2}))?$");

    public static DateTimer GetInstance() => new();

    public string GetUtcDtInTargetTz(string utcDt) =>
        GetUtcDtInTargetTz(utcDt, TZ_UTC, FORMAT_FULL_DT);

    public string GetUtcDtInTargetTz(string utcDt, string targetTz, string format) =>
        GetSourceDtIntoTargetTz(utcDt, TZ_UTC, targetTz, format);

    public string GetSourceDtIntoTargetTz(string sourceDt, string sourceTz) =>
        GetSourceDtIntoTargetTz(sourceDt, sourceTz, TZ_UTC, FORMAT_FULL_DT);

    public string GetSourceDtIntoTargetTz(string sourceDt, string sourceTz, string targetTz, string format)
    {
        var match = DtPattern.Match(sourceDt);
        if (!match.Success)
            throw new ArgumentException("DateTimer: wrong date " + sourceDt);
        var sourceLocal = new DateTime(
            int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture),
            match.Groups[4].Success ? int.Parse(match.Groups[4].Value, CultureInfo.InvariantCulture) : 0,
            match.Groups[5].Success ? int.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture) : 0,
            match.Groups[6].Success ? int.Parse(match.Groups[6].Value, CultureInfo.InvariantCulture) : 0,
            DateTimeKind.Unspecified);
        var sourceOffset = TimeZoneInfo.FindSystemTimeZoneById(sourceTz);
        var targetOffset = TimeZoneInfo.FindSystemTimeZoneById(targetTz);
        var utc = TimeZoneInfo.ConvertTimeToUtc(sourceLocal, sourceOffset);
        var target = TimeZoneInfo.ConvertTimeFromUtc(utc, targetOffset);
        return target.ToString(format, CultureInfo.InvariantCulture);
    }

    public string GetNowDtIntoTargetTz() => GetNowDtIntoTargetTz(TZ_UTC, FORMAT_FULL_DT);

    public string GetNowDtIntoTargetTz(string targetTz, string format)
    {
        var targetOffset = TimeZoneInfo.FindSystemTimeZoneById(targetTz);
        var target = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, targetOffset);
        return target.ToString(format, CultureInfo.InvariantCulture);
    }
}
