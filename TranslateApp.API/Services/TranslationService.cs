using System.Text.Json;
using System.Web;

namespace TranslateApp.API.Services;

public class TranslationService(HttpClient httpClient)
{
    private static readonly Dictionary<string, string> SupportedLanguages = new()
    {
        { "tr", "Türkçe" },
        { "en", "İngilizce" },
        { "de", "Almanca" },
        { "fr", "Fransızca" },
        { "es", "İspanyolca" }
    };

    public IReadOnlyDictionary<string, string> GetSupportedLanguages() => SupportedLanguages;

    public async Task<string> TranslateAsync(string text, string sourceLang, string targetLang)
    {
        var encodedText = HttpUtility.UrlEncode(text);
        var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={sourceLang}&tl={targetLang}&dt=t&q={encodedText}";

        var response = await httpClient.GetStringAsync(url);

        using var doc = JsonDocument.Parse(response);
        var root = doc.RootElement;

        var translatedParts = root[0].EnumerateArray()
            .Where(segment => segment.ValueKind == JsonValueKind.Array && segment.GetArrayLength() > 0)
            .Select(segment => segment[0].GetString() ?? string.Empty);

        return string.Concat(translatedParts);
    }
}
