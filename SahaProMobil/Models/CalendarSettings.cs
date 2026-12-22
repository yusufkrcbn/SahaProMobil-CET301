namespace SahaProMobil.Models;

internal static class CalendarSettings
{
    public const int OpeningHour = 12;
    public const int ClosingHour = 24;
    public const int SlotMinutes = 60;

    public static IEnumerable<(DateTime Start, DateTime End)> GetSlots(DateTime date)
    {
        var opening = date.Date.AddHours(OpeningHour);
        var closing = date.Date.AddHours(ClosingHour);
        var duration = TimeSpan.FromMinutes(SlotMinutes);

        for (var start = opening; start + duration <= closing; start += duration)
            yield return (start, start + duration);
    }
}
