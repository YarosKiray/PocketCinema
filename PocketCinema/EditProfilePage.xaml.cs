using System.Text;
using System.Text.Json;

namespace PocketCinema;

public partial class EditProfilePage : ContentPage
{
    private static readonly HttpClient _httpClient = new HttpClient();

    private const string ServerUrl = "http://192.168.50.207:5000/api/profile/update";

    public EditProfilePage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var profileData = new
        {
            username = NameEntry.Text,
            city = CityEntry.Text
        };

        string json = JsonSerializer.Serialize(profileData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage response = await _httpClient.PostAsync(ServerUrl, content);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Успіх", "Профіль успішно оновлено на сервері!", "ОК");

                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Помилка", $"Сервер повернув помилку: {response.StatusCode}", "ОК");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка зв'язку", $"Не вдалося з'єднатися з сервером. Перевірте мережу. ({ex.Message})", "ОК");
        }
    }
}