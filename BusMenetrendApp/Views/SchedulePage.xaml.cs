using BusMenetrendApp.Services;
using BusMenetrendApp.Data;
using BusMenetrendApp.Models;

namespace BusMenetrendApp.Views;

public partial class SchedulePage : ContentPage
{
    ApiService api = new();
    Database db;

    public SchedulePage(Database database)
    {
        InitializeComponent();
        db = database;
        LoadData();
    }

    async void LoadData()
    {
        Routes.ItemsSource = await api.GetBusRoutesAsync();
    }

    async void OnFavoriteClicked(object sender, EventArgs e)
    {
        var route = (sender as Button).BindingContext as BusRoute;
        await db.SaveRouteAsync(route);
        await DisplayAlert("Mentve", "Hozzáadva a kedvencekhez", "OK");
    }
}
