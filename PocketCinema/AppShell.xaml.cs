namespace PocketCinema;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SeriesDetailsPage), typeof(SeriesDetailsPage));
    }
}