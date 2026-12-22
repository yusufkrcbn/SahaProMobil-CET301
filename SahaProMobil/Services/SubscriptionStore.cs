using SahaProMobil.Models;
using SQLite;

namespace SahaProMobil.Services;

internal static class SubscriptionStore
{
    private static readonly Lazy<Task<SQLiteAsyncConnection>> database = new(OpenAsync);

    private static async Task<SQLiteAsyncConnection> OpenAsync()
    {
        var connection = new SQLiteAsyncConnection(
            Path.Combine(FileSystem.AppDataDirectory, "sahapro.db3"));
        await connection.CreateTableAsync<Subscription>();
        await connection.CreateTableAsync<Reservation>();
        return connection;
    }

    public static async Task<bool> TrySaveAsync(Subscription subscription)
    {
        var connection = await database.Value;
        var startMinute = subscription.StartMinute!.Value;
        var endMinute = startMinute + subscription.DurationMinutes!.Value;
        var today = DateTime.Today;
        bool saved = false;

        await connection.RunInTransactionAsync(db =>
        {
            var otherSubscribers = db.Table<Subscription>()
                .Where(item => item.Id != subscription.Id && item.Weekday == subscription.Weekday)
                .ToList();

            bool subscriberConflict = otherSubscribers.Any(item =>
                item.StartMinute is int otherStart &&
                item.DurationMinutes is int otherDuration &&
                startMinute < otherStart + otherDuration && endMinute > otherStart);

            bool reservationConflict = db.Table<Reservation>()
                .Where(item => item.End > today)
                .ToList()
                .Any(item => subscription.Overlaps(item.Start, item.End));

            if (subscriberConflict || reservationConflict)
                return;

            if (subscription.Id == 0)
                db.Insert(subscription);
            else if (db.Update(subscription) == 0)
                throw new InvalidOperationException("Abone kaydı bulunamadı.");

            saved = true;
        });

        return saved;
    }

    public static async Task DeleteAsync(Subscription subscription)
    {
        var connection = await database.Value;
        await connection.DeleteAsync(subscription);
    }

    public static async Task<List<Subscription>> GetAllAsync()
    {
        var connection = await database.Value;
        return await connection.Table<Subscription>().ToListAsync();
    }
}
