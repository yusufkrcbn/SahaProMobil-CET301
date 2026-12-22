using SQLite;

namespace SahaProMobil.Models;

public sealed class BusinessInfo
{
    [PrimaryKey]
    public int Id { get; set; } = 1;
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Contact { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Services { get; set; } = "";
}
