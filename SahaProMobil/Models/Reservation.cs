using SQLite;

namespace SahaProMobil.Models;

public sealed class Reservation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
}

public sealed record CalendarSlot(DateTime Start, DateTime End, Reservation? Booking)
{
    public string Caption => $"{Start:HH:mm} – {End:HH:mm} · " +
        (Booking is null ? "Müsait" : $"Rezerve · {Booking.CustomerName}");
}
