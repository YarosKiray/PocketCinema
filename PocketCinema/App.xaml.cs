namespace PocketCinema;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Никаких проверок при запуске, просто пускаем в приложение
        MainPage = new AppShell();
    }
}