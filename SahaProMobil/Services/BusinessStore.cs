using SahaProMobil.Models;
using SQLite;

namespace SahaProMobil.Services;

internal static class BusinessStore
{
    private static readonly Lazy<Task<SQLiteAsyncConnection>> database = new(OpenAsync);

    private static async Task<SQLiteAsyncConnection> OpenAsync()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "sahapro.db3");
        var connection = new SQLiteAsyncConnection(path);
        await connection.CreateTableAsync<BusinessInfo>();
        return connection;
    }

    public static async Task<BusinessInfo?> LoadAsync()
    {
        var connection = await database.Value;
        return await connection.FindAsync<BusinessInfo>(1);
    }

    public static async Task SaveAsync(BusinessInfo business)
    {
        var connection = await database.Value;
        await connection.InsertOrReplaceAsync(business);
    }
}
