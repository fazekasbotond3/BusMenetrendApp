using BusMenetrendApp.Data;

namespace BusMenetrendApp.Views;

public partial class FavoritesPage2 : ContentPage
{
    Database db;

    public FavoritesPage2(Database database)
    {
        InitializeComponent();
        db = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Favs.ItemsSource = await db.GetRoutesAsync();
    }
}
