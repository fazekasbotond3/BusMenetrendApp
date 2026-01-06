namespace BusMenetrendApp.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnScheduleClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//SchedulePage");

    private async void OnFavoritesClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//FavoritesPage2");
}
