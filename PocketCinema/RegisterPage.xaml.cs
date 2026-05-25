using System.Text;
using System.Text.Json;

namespace PocketCinema;

public partial class RegisterPage : ContentPage
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private const string ServerUrl = "http://192.168.50.207:5000/api/register";

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var registerData = new
        {
            username = UsernameEntry.Text,
            password = PasswordEntry.Text,
            city = CityEntry.Text
        };

        string json = JsonSerializer.Serialize(registerData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage response = await _httpClient.PostAsync(ServerUrl, content);
            string jsonResponse = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Успіх!", "Акаунт створено. Тепер ви можете увійти.", "ОК");
                await Navigation.PopAsync(); 
            }
            else
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonResponse);
                string errorMsg = data != null && data.ContainsKey("message") ? data["message"].GetString() : "Помилка реєстрації";
                await DisplayAlert("Помилка", errorMsg, "ОК");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка мережі", "Немає зв'язку з сервером", "ОК");
        }
    }
}