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

    public static async Task<List<Subscription>> GetAllAsync()
    {
        var connection = await database.Value;
        return await connection.Table<Subscription>().ToListAsync();
    }
}
