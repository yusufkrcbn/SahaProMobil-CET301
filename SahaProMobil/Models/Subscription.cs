using SQLite;

namespace SahaProMobil.Models;

public sealed class Subscription
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public int? Weekday { get; set; }
    public int? StartMinute { get; set; }
    public int? DurationMinutes { get; set; }

    [Ignore]
    public string Schedule
    {
        get
        {
            if (Weekday is not int day || StartMinute is not int minute)
                return "Haftalık saat atanmadı";

            var culture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
            string label = culture.DateTimeFormat.GetDayName((DayOfWeek)day);
            return $"{label} · {minute / 60:00}:{minute % 60:00}";
        }
    }

    public bool Overlaps(DateTime start, DateTime end)
    {
        if (Weekday != (int)start.DayOfWeek ||
            StartMinute is not int minute || DurationMinutes is not int duration)
            return false;

        var subscriptionStart = start.Date.AddMinutes(minute);
        return start < subscriptionStart.AddMinutes(duration) && end > subscriptionStart;
    }
}
