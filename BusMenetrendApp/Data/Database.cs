using SQLite;
using BusMenetrendApp.Models;

namespace BusMenetrendApp.Data;

public class Database
{
    private readonly SQLiteAsyncConnection _database;

    public Database(string path)
    {
        _database = new SQLiteAsyncConnection(path);
        _database.CreateTableAsync<BusRoute>().Wait();
    }

    public Task<List<BusRoute>> GetRoutesAsync()
        => _database.Table<BusRoute>().ToListAsync();

    public Task<int> SaveRouteAsync(BusRoute route)
        => _database.InsertAsync(route);
}
