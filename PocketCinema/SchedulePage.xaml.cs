using System.Net.Http.Json;

namespace PocketCinema;

public partial class SchedulePage : ContentPage
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private const string ServerBaseUrl = "http://192.168.50.207:5000";

    private Button _activeDayButton;

    public SchedulePage()
    {
        InitializeComponent();

        _activeDayButton = BtnЧТ;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_activeDayButton != null)
        {
            await LoadScheduleAsync(_activeDayButton.Text);
        }
    }

    private async Task LoadScheduleAsync(string dayCode)
    {
        try
        {
            string url = $"{ServerBaseUrl}/api/schedule/{dayCode}";

            var result = await _httpClient.GetFromJsonAsync<List<ScheduleItem>>(url);

            if (result != null && result.Count > 0)
            {
                foreach (var item in result)
                {
                    item.PosterUrl = $"{ServerBaseUrl}/posters/{item.poster_path}";
                }

                ScheduleList.ItemsSource = result;
                ScheduleList.IsVisible = true;
                EmptyLabel.IsVisible = false;
            }
            else
            {
                ScheduleList.IsVisible = false;
                EmptyLabel.IsVisible = true;
            }
        }
        catch (Exception)
        {
            await DisplayAlert("Помилка", "Не вдалося завантажити розклад виходу серій.", "ОК");
        }
    }

    private async void OnDayClicked(object sender, EventArgs e)
    {
        if (sender is Button clickedButton)
        {
            if (_activeDayButton == clickedButton) return; 

            if (_activeDayButton != null)
            {
                _activeDayButton.BackgroundColor = Color.FromArgb("#2C2C2C");
            }

            clickedButton.BackgroundColor = Color.FromArgb("#6200EE");
            _activeDayButton = clickedButton;

            await LoadScheduleAsync(clickedButton.Text);
        }
    }
}

public class ScheduleItem
{
    public string title { get; set; }
    public string release_day { get; set; }
    public string poster_path { get; set; }
    public string PosterUrl { get; set; }
}