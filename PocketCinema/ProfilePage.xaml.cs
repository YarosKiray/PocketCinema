using System.Text.Json;

namespace PocketCinema;

public partial class ProfilePage : ContentPage
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private const string BaseServerUrl = "http://192.168.50.207:5000/api/profile";

    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        int userId = Preferences.Default.Get("user_id", -1);

        if (userId == -1)
        {
            UsernameLabel.Text = "Гість";
            CityLabel.Text = "Локальний акаунт";

            LoginBtn.IsVisible = true;
            EditBtn.IsVisible = false;
            LogoutBtn.IsVisible = false;

            DaysLabel.Text = "0";
            EpisodesLabel.Text = "0";
            RatingLabel.Text = "0.0";
        }
        else
        {
            LoginBtn.IsVisible = false;
            EditBtn.IsVisible = true;
            LogoutBtn.IsVisible = true;

            await LoadProfileDataAsync(userId);

            await LoadUserStatsAsync(userId);
        }
    }

    private async Task LoadProfileDataAsync(int userId)
    {
        try
        {
            UsernameLabel.Text = "Завантаження...";

            string url = $"{BaseServerUrl}/{userId}";
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonResponse);

                if (data != null)
                {
                    UsernameLabel.Text = data.ContainsKey("username") ? data["username"] : "Без імені";
                    CityLabel.Text = data.ContainsKey("city") ? data["city"] : "Місто не вказано";
                }
            }
            else
            {
                UsernameLabel.Text = "Помилка завантаження";
                CityLabel.Text = "Перевірте підключення";
            }
        }
        catch
        {
            UsernameLabel.Text = "Помилка мережі";
            CityLabel.Text = "Немає зв'язку з сервером";
        }
    }

    private async Task LoadUserStatsAsync(int userId)
    {
        try
        {
            string url = $"{BaseServerUrl}/{userId}/stats";
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonResponse);

                if (data != null)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        DaysLabel.Text = data.ContainsKey("days") ? data["days"].GetDouble().ToString("F1") : "0";
                        EpisodesLabel.Text = data.ContainsKey("episodes") ? data["episodes"].GetInt32().ToString() : "0";
                        RatingLabel.Text = data.ContainsKey("average_rating") ? data["average_rating"].GetDouble().ToString("F1") : "0.0";
                    });
                }
            }
        }
        catch
        {
           
        }
    }

    private async void OnLoginBtnClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage());
    }

    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditProfilePage());
    }

    private async void OnAppSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("У розробці", "Тут будуть налаштування додатку.", "ОК");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert("Вихід", "Ви впевнені, що хочете вийти з акаунту?", "Так", "Ні");
        if (answer)
        {
            Preferences.Default.Remove("user_id");

            OnAppearing();
        }
    }
}