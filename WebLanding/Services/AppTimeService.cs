namespace WebLanding.Services;

public interface IAppTimeService
{
    DateTime ToAppTime(DateTime utcDateTime);
}

/// <summary>
/// Переводит UTC-время в часовой пояс сайта из конфигурации (по умолчанию Europe/Moscow).
/// </summary>
public class AppTimeService : IAppTimeService
{
    private readonly TimeZoneInfo _timeZone;

    public AppTimeService(IConfiguration configuration)
    {
        var configured = configuration["TimeZoneId"];
        _timeZone = ResolveTimeZone(configured);
    }

    public DateTime ToAppTime(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(utc, _timeZone);
    }

    private static TimeZoneInfo ResolveTimeZone(string? id)
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(id))
            candidates.Add(id.Trim());

        candidates.Add("Europe/Moscow");
        candidates.Add("Russian Standard Time");

        foreach (var candidate in candidates)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(candidate);
            }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }

        return TimeZoneInfo.CreateCustomTimeZone("MSK", TimeSpan.FromHours(3), "Moscow Time", "Moscow Time");
    }
}
