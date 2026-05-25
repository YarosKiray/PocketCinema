using System.Net.Http.Json;
using System.Text.Json;

namespace PocketCinema;

public partial class SeriesDetailsPage : ContentPage
{
    private Series _currentSeries;

    private static readonly HttpClient _httpClient = new HttpClient();

    public SeriesDetailsPage(Series selectedSeries)
    {
        InitializeComponent();

        _currentSeries = selectedSeries;
        BindingContext = _currentSeries;

        Shell.SetTabBarIsVisible(this, false);

        LoadEpisodes();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadUserStatusAsync();
    }

    async void LoadEpisodes()
    {
        string url = $"http://192.168.50.207:5000/api/series/{_currentSeries.Id}/episodes";
        try
        {
            var episodes = await _httpClient.GetFromJsonAsync<List<Episode>>(url);
            EpisodesList.ItemsSource = episodes;
        }
        catch { /* Ігноруємо помилки, якщо серій ще немає */ }
    }

    private async Task LoadUserStatusAsync()
    {
        int userId = Preferences.Default.Get("user_id", -1);
        if (userId == -1) return; 

        string url = $"http://192.168.50.207:5000/api/user/{userId}/series/{_currentSeries.Id}";
        try
        {
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonResponse);

                if (data != null)
                {
                    if (data.ContainsKey("status"))
                    {
                        string status = data["status"].GetString();
                        if (status != "Не додано" && status != "Не дивився")
                        {
                            StatusPicker.SelectedItem = status;
                        }
                    }

                    if (data.ContainsKey("rating"))
                    {
                        RatingSlider.Value = data["rating"].GetDouble();
                    }
                }
            }
        }
        catch { /* Ігноруємо помилки зв'язку при завантаженні статусу */ }
    }

    async void OnEpisodeSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Episode selectedEpisode)
        {
            Preferences.Set("LastWatchedId", _currentSeries.Id);
            Preferences.Set("LastWatchedTitle", _currentSeries.Title);
            Preferences.Set("LastWatchedEpisode", $"Серія {selectedEpisode.EpisodeNumber}");
            Preferences.Set("LastWatchedPoster", _currentSeries.PosterPath);

            await Navigation.PushModalAsync(new VideoPlayerPage(selectedEpisode.VideoUrl));
            ((CollectionView)sender).SelectedItem = null;
        }
    }

    private async void OnWatchClicked(object sender, EventArgs e)
    {
        var episodes = EpisodesList.ItemsSource as List<Episode>;

        if (episodes != null && episodes.Count > 0)
        {
            var firstEpisode = episodes[0];

            Preferences.Set("LastWatchedId", _currentSeries.Id);
            Preferences.Set("LastWatchedTitle", _currentSeries.Title);
            Preferences.Set("LastWatchedEpisode", $"Серія {firstEpisode.EpisodeNumber}");
            Preferences.Set("LastWatchedPoster", _currentSeries.PosterPath);

            await Navigation.PushModalAsync(new VideoPlayerPage(firstEpisode.VideoUrl));
        }
        else
        {
            await DisplayAlert("Упс", "Серії ще не завантажені або їх немає.", "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        int userId = Preferences.Default.Get("user_id", -1);
        if (userId == -1)
        {
            await DisplayAlert("Увага", "Тільки авторизовані користувачі можуть зберігати аніме у свій список. Будь ласка, увійдіть у профіль.", "ОК");
            return;
        }

        var updatedData = new
        {
            status = StatusPicker.SelectedItem?.ToString() ?? "Не дивився",
            rating = RatingSlider.Value
        };

        string url = $"http://192.168.50.207:5000/api/user/{userId}/series/{_currentSeries.Id}/update";

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, updatedData);
            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Успіх", "Дані збережені у ваш список!", "OK");
            }
            else
            {
                await DisplayAlert("Помилка", "Не вдалося зберегти дані на сервері.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка зв'язку", ex.Message, "OK");
        }
    }
}