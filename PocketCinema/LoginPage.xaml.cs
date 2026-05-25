using System.Text;
using System.Text.Json;

namespace PocketCinema;

public partial class LoginPage : ContentPage
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private const string ServerUrl = "http://192.168.50.207:5000/api/login";

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Проверяем, чтобы поля не были пустыми перед отправкой
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Увага", "Будь ласка, заповніть усі поля", "ОК");
            return;
        }

        var loginData = new { username = UsernameEntry.Text, password = PasswordEntry.Text };
        string json = JsonSerializer.Serialize(loginData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage response = await _httpClient.PostAsync(ServerUrl, content);
            string jsonResponse = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonResponse);
                if (data != null && data.ContainsKey("user_id"))
                {
                    int userId = data["user_id"].GetInt32();

                    Preferences.Default.Set("user_id", userId);

                    if (Navigation.NavigationStack.Count > 1)
                    {
                        await Navigation.PopAsync();
                    }
                    else
                    {
                        Application.Current.MainPage = new AppShell();
                    }
                }
            }
            else
            {
                await DisplayAlert("Помилка", "Невірний логін або пароль", "ОК");
            }
        }
        catch (Exception)
        {
            await DisplayAlert("Помилка мережі", "Немає зв'язку з сервером", "ОК");
        }
    }

    private async void OnRegisterTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}