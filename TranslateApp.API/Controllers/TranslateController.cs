using Microsoft.AspNetCore.Mvc;
using TranslateApp.API.Services;

namespace TranslateApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TranslateController(TranslationService translationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Translate([FromBody] TranslateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(new { error = "Metin boş olamaz." });

        var result = await translationService.TranslateAsync(request.Text, request.SourceLang, request.TargetLang);
        return Ok(new { translatedText = result });
    }

    [HttpGet("languages")]
    public IActionResult GetLanguages()
    {
        var languages = translationService.GetSupportedLanguages()
            .Select(kv => new { code = kv.Key, name = kv.Value });
        return Ok(languages);
    }
}

public record TranslateRequest(string Text, string SourceLang, string TargetLang);
