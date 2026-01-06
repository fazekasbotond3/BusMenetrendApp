using BusMenetrendApp.Models;

namespace BusMenetrendApp.Services;

public class ApiService
{
    public async Task<List<BusRoute>> GetBusRoutesAsync()
    {
        await Task.Delay(1000); // API szimuláció

        return new List<BusRoute>
        {
            new BusRoute { RouteNumber="12", From="Belváros", To="Egyetem", Time="08:15" },
            new BusRoute { RouteNumber="24", From="Állomás", To="Kórház", Time="09:30" },
            new BusRoute { RouteNumber="7", From="Lakótelep", To="Belváros", Time="10:00" }
        };
    }
}
