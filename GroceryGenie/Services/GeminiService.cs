using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;    

    public GeminiService(IConfiguration configuration)
    {
        var key = configuration["Gemini:ApiKey"];
        if (string.IsNullOrEmpty(key))
            throw new ArgumentNullException("Gemini:ApiKey appsettings.json'da tanımlı değil.");

        _apiKey = key;
        _httpClient = new HttpClient();
    }

    public async Task<string> GetCalorieEstimateAsync(string fat, string protein)
    {
        string prompt = $"Bir ürün {fat} gram yağ, {protein} gram protein içeriyor. Tahmini kaç kalori eder?";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={_apiKey}",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var errorJson = await response.Content.ReadAsStringAsync();
            throw new Exception($"Gemini API çağrısı başarısız: {response.StatusCode} - {errorJson}");
        }

        var responseString = await response.Content.ReadAsStringAsync();

        using var jsonDoc = JsonDocument.Parse(responseString);
        var root = jsonDoc.RootElement;

        if (root.TryGetProperty("candidates", out var candidates) &&
          candidates.GetArrayLength() > 0 &&
          candidates[0].TryGetProperty("content", out var contentEl) &&
          contentEl.TryGetProperty("parts", out var parts) &&
          parts.GetArrayLength() > 0 &&
          parts[0].TryGetProperty("text", out var textElement))
        {
            return textElement.GetString() ?? "Kalori bilgisi alınamadı.";
        }
        else
        {
            return "Kalori bilgisi alınamadı (yetersiz cevap).";
        }
    }
}
