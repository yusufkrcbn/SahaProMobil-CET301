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
        return connection;
    }

    public static async Task SaveAsync(Subscription subscription)
    {
        var connection = await database.Value;
        if (subscription.Id == 0)
            await connection.InsertAsync(subscription);
        else if (await connection.UpdateAsync(subscription) == 0)
            throw new InvalidOperationException("Abone kaydı bulunamadı.");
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
