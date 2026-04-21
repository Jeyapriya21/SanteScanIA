using System.Text;
using System.Text.Json;
using SanteScan.Api.Services.Interfaces;

namespace SanteScan.Api.Services;

public class AiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AiService> _logger;

    public AiService(HttpClient httpClient, ILogger<AiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> SummarizeReportAsync(string rawText)
    {
        var prompt = $"Tu es un assistant médical. Résume ce bilan de santé de manière simple et rassurante : {rawText}. " +
                     "Indique si c'est bon ou s'il faut surveiller quelque chose. Termine par : Merci de consulter votre médecin.";

        var requestBody = new { model = "llama3", prompt = prompt, stream = false };
        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync("http://localhost:11434/api/generate", content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResponse);
            return doc.RootElement.GetProperty("response").GetString() ?? "Résumé indisponible.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur de communication avec Ollama");
            return "L'IA est temporairement indisponible.";
        }
    }
}