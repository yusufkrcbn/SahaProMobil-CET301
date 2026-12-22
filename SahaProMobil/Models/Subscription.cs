using SQLite;

namespace SahaProMobil.Models;

public sealed class Subscription
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
}
