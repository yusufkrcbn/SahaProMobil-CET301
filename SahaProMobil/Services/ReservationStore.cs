using SahaProMobil.Models;
using SQLite;

namespace SahaProMobil.Services;

internal static class ReservationStore
{
    private static readonly Lazy<Task<SQLiteAsyncConnection>> database = new(OpenAsync);

    private static async Task<SQLiteAsyncConnection> OpenAsync()
    {
        var connection = new SQLiteAsyncConnection(
            Path.Combine(FileSystem.AppDataDirectory, "sahapro.db3"));
        await connection.CreateTableAsync<Reservation>();
        await connection.CreateTableAsync<Subscription>();
        return connection;
    }

    public static async Task<List<Reservation>> GetDayAsync(DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        var connection = await database.Value;
        return await connection.Table<Reservation>()
            .Where(booking => booking.Start < end && booking.End > start)
            .ToListAsync();
    }

    public static async Task<bool> TryAddAsync(Reservation booking)
    {
        var connection = await database.Value;
        bool added = false;

        await connection.RunInTransactionAsync(db =>
        {
            var conflict = db.Table<Reservation>().FirstOrDefault(existing =>
                existing.Start < booking.End && existing.End > booking.Start);

            bool subscriptionConflict = db.Table<Subscription>().ToList()
                .Any(item => item.Overlaps(booking.Start, booking.End));

            if (conflict is null && !subscriptionConflict)
                added = db.Insert(booking) == 1;
        });

        return added;
    }

    public static async Task DeleteAsync(Reservation booking)
    {
        var connection = await database.Value;
        await connection.DeleteAsync(booking);
    }
}
