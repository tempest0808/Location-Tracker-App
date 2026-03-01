using SQLite;
using System.IO;
using System.Threading.Tasks;

namespace TrackerApp1.Services;
public static class DatabaseConnection
{
    private static SQLiteAsyncConnection _database;

    public static async Task InitializeDatabaseAsync()
    {
        string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LocationData.db");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<Location>(); // Create table for storing location data
    }

    public static Task<List<Location>> GetLocationsAsync()
    {
        return _database.Table<Location>().ToListAsync();
    }

    public static Task<int> SaveLocationAsync(Location location)
    {
        return _database.InsertAsync(location);
    }

    public static Task<int> DeleteLocationAsync(Location location)
    {
        return _database.DeleteAsync(location);
    }
}
