using SQLite;

namespace BusMenetrendApp.Models;

public class BusRoute
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string RouteNumber { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public string Time { get; set; }
}
