using CommunityToolkit.Maui.Views;

namespace PocketCinema;

public partial class VideoPlayerPage : ContentPage
{
    public VideoPlayerPage(string videoUrl)
    {
        InitializeComponent();

        // Добавляем адрес сервера, если это просто имя файла
        if (!videoUrl.StartsWith("http"))
        {
            videoUrl = $"http://192.168.50.207:5000/video/{videoUrl}";
        }

        // Теперь плеер получит правильную ссылку
        mainPlayer.Source = MediaSource.FromUri(videoUrl);
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        mainPlayer.Stop();
        await Navigation.PopModalAsync();
    }
}