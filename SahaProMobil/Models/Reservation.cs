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

public sealed record CalendarSlot(
    DateTime Start, DateTime End, Reservation? Booking, Subscription? Subscriber)
{
    public string Caption
    {
        get
        {
            string status = Booking is not null ? $"Rezerve · {Booking.CustomerName}"
                : Subscriber is not null ? $"Abone · {Subscriber.Name}" : "Müsait";
            return $"{Start:HH:mm} – {End:HH:mm} · {status}";
        }
    }
}
