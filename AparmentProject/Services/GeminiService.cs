using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AparmentProject.Services
{
    public class GeminiService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        // Free Tier kullanım sayacı
        private int _dailyUsage = 0;
        private DateTime _lastReset = DateTime.UtcNow.Date;

        private const int DAILY_LIMIT = 20; // Free Tier günlük limiti

        public GeminiService(IConfiguration configuration, HttpClient httpClient)
        {
            _apiKey = configuration["Gemini:ApiKey"];
            if (string.IsNullOrEmpty(_apiKey))
                throw new Exception("Gemini API Key bulunamadı!");

            _httpClient = httpClient;
        }

        public async Task<string> SoruSorAsync(string prompt)
        {
            // Günlük kullanım sıfırlama
            if (_lastReset < DateTime.UtcNow.Date)
            {
                _dailyUsage = 0;
                _lastReset = DateTime.UtcNow.Date;
            }

            if (_dailyUsage >= DAILY_LIMIT)
            {
                // Kota doldu
                return "{\"problem\":\"API kota limiti aşıldı.\",\"actions\":[\"Lütfen yarın tekrar deneyin veya ücretli plan kullanın\"]}";
            }

            string[] modelOrder = new[]
            {
                "gemini-2.5-flash",
                "gemini-1.5-pro"
            };

            foreach (var model in modelOrder)
            {
                var response = await TryModelAsync(model, prompt);

                // Başarılı JSON döndüyse direkt dön
                if (!response.Contains("\"problem\":"))
                {
                    _dailyUsage++; // Başarılı kullanım sayısını artır
                    return response;
                }

                // Eğer kota veya model hatası değilse döndür
                if (!response.Contains("TooManyRequests") && !response.Contains("NotFound") && !response.Contains("RESOURCE_EXHAUSTED"))
                    return response;

                // Kota/model hatasında diğer modele geç
            }

            // Tüm modeller başarısızsa fallback mesajı
            return "{\"problem\":\"Tüm modeller geçici olarak kullanılamıyor.\",\"actions\":[\"Lütfen daha sonra tekrar deneyin\",\"Sistem yöneticisine başvurun\"]}";
        }

        private async Task<string> TryModelAsync(string modelName, string prompt)
        {
            var url = $"https://generativelanguage.googleapis.com/v1/models/{modelName}:generateContent?key={_apiKey}";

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
                },
                generationConfig = new
                {
                    temperature = 0.3,
                    maxOutputTokens = 500
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(url, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var safeError = responseString.Replace("\"", "'").Replace("\n", " ").Replace("\r", " ");
                    return $"{{\"problem\": \"API Hatası ({modelName})\", \"actions\": [\"{response.StatusCode}\", \"Detay: {safeError}\"]}}";
                }

                using var doc = JsonDocument.Parse(responseString);

                if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                    return $"{{\"problem\": \"Geçersiz API yanıtı ({modelName})\", \"actions\": [\"Cevap parse edilemedi\"]}}";

                var rawText = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return CleanJsonResponse(rawText);
            }
            catch (Exception ex)
            {
                var safeMessage = ex.Message.Replace("\"", "'").Replace("\n", " ").Replace("\r", " ");
                return $"{{\"problem\": \"Bağlantı veya parse hatası ({modelName})\", \"actions\": [\"{safeMessage}\"]}}";
            }
        }

        private string CleanJsonResponse(string input)
        {
            if (string.IsNullOrEmpty(input)) return "{}";

            var cleaned = input.Trim();
            cleaned = Regex.Replace(cleaned, @"```json\s*|```\s*", "");

            int start = cleaned.IndexOf('{');
            int end = cleaned.LastIndexOf('}');
            if (start != -1 && end != -1 && end > start)
                cleaned = cleaned.Substring(start, (end - start) + 1);

            if (!cleaned.StartsWith("{") || !cleaned.EndsWith("}"))
                return "{}";

            return cleaned.Trim();
        }
    }
}