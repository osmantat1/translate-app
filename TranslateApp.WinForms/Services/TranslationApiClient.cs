using System.Net.Http.Json;
using System.Text.Json;

namespace TranslateApp.WinForms.Services;

public class TranslationApiClient
{
    private readonly HttpClient _http;
    private const string BaseUrl = "http://localhost:5092";

    public TranslationApiClient()
    {
        _http = new HttpClient { BaseAddress = new Uri(BaseUrl) };
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<string> TranslateAsync(string text, string sourceLang, string targetLang)
    {
        var response = await _http.PostAsJsonAsync("/api/translate", new
        {
            text,
            sourceLang,
            targetLang
        });

        response.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return doc.RootElement.GetProperty("translatedText").GetString() ?? string.Empty;
    }
}
