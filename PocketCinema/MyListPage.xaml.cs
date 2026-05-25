using System.Text.Json;
using Microsoft.Maui.Controls;

namespace PocketCinema;

public partial class MyListPage : ContentPage
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private const string ServerBaseUrl = "http://192.168.50.207:5000";

    private List<UserListItem> _fullList = new List<UserListItem>();
    private Button _currentFilterButton;

    public MyListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMyListAsync();
    }

    private async Task LoadMyListAsync()
    {
        int userId = Preferences.Default.Get("user_id", -1);

        if (userId == -1)
        {
            GuestView.IsVisible = true;
            UserView.IsVisible = false;
        }
        else
        {
            GuestView.IsVisible = false;
            UserView.IsVisible = true;

            try
            {
                string url = $"{ServerBaseUrl}/api/user/{userId}/list";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    var listData = JsonSerializer.Deserialize<List<UserListItem>>(jsonResponse);

                    if (listData != null)
                    {
                        foreach (var item in listData)
                        {
                            item.PosterUrl = $"{ServerBaseUrl}/posters/{item.poster_path}";
                        }

                        _fullList = listData;
                        ApplyFilter("Всі");
                    }
                }
            }
            catch (Exception)
            {
                await DisplayAlert("Помилка", "Не вдалося завантажити список.", "ОК");
            }
            finally
            {
                ListRefreshView.IsRefreshing = false;
            }
        }
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        if (sender is Button clickedButton)
        {
            if (_currentFilterButton != null)
            {
                _currentFilterButton.BackgroundColor = Color.FromArgb("#2C2C2C");
            }

            clickedButton.BackgroundColor = Color.FromArgb("#6200EE");
            _currentFilterButton = clickedButton;

            ApplyFilter(clickedButton.Text);
        }
    }

    private void ApplyFilter(string status)
    {
        if (status == "Всі")
        {
            MySeriesList.ItemsSource = _fullList;
        }
        else
        {
            var filteredList = _fullList.Where(item => item.status == status).ToList();
            MySeriesList.ItemsSource = filteredList;
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage());
    }

    private async void OnRefreshRequested(object sender, EventArgs e)
    {
        await LoadMyListAsync();
    }

    private async void OnSeriesSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is UserListItem selectedItem)
        {
            var seriesToOpen = new Series
            {
                Id = selectedItem.series_id,
                Title = selectedItem.title,
                PosterPath = selectedItem.PosterUrl
            };

            await Navigation.PushAsync(new SeriesDetailsPage(seriesToOpen));
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}

public class UserListItem
{
    public int series_id { get; set; }
    public string title { get; set; }
    public string poster_path { get; set; }
    public string status { get; set; }
    public double rating { get; set; }
    public string PosterUrl { get; set; }
}