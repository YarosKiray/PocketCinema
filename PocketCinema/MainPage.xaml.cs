using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PocketCinema;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Series> SeriesList { get; set; } = new();
    private List<Series> _allSeries = new();
    private readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;

        _ = LoadSeries();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (Preferences.ContainsKey("LastWatchedTitle"))
        {
            ContinueTitle.Text = Preferences.Get("LastWatchedTitle", "Назва серіалу");
            ContinueInfo.Text = Preferences.Get("LastWatchedEpisode", "Серія 1");

            string posterUrl = Preferences.Get("LastWatchedPoster", "");
            ContinuePoster.Source = posterUrl;

            ContinueWatchingBlock.IsVisible = true;
        }
        else
        {
            ContinueWatchingBlock.IsVisible = false;
        }
    }

    private async Task LoadSeries()
    {
        try
        {
            string url = "http://192.168.50.207:5000/api/series";

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = await _httpClient.GetFromJsonAsync<List<Series>>(url, options);

            if (result != null)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    SeriesList.Clear();
                    _allSeries.Clear();
                    foreach (var s in result)
                    {
                        if (!string.IsNullOrEmpty(s.PosterPath) && !s.PosterPath.StartsWith("http"))
                        {
                            s.PosterPath = $"http://192.168.50.207:5000/posters/{s.PosterPath}";
                        }

                        SeriesList.Add(s);
                        _allSeries.Add(s);
                    }
                });
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка мережі", ex.Message, "OK");
        }
    }

    private async void OnSeriesSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Series selectedSeries)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Navigation.PushAsync(new SeriesDetailsPage(selectedSeries));
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue ?? "";
        var filtered = string.IsNullOrWhiteSpace(searchText)
            ? _allSeries
            : _allSeries.Where(s => s.Title != null && s.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

        SeriesList.Clear();
        foreach (var series in filtered)
        {
            SeriesList.Add(series);
        }
    }

    private async void OnContinueWatchingTapped(object sender, EventArgs e)
    {
        if (Preferences.ContainsKey("LastWatchedId"))
        {
            int savedId = Preferences.Get("LastWatchedId", -1);

            var targetSeries = _allSeries.FirstOrDefault(s => s.Id == savedId);

            if (targetSeries != null)
            {
                await Navigation.PushAsync(new SeriesDetailsPage(targetSeries));
            }
        }
    }
}