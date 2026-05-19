using BackendLab1.Dtos;
using System.Text;
using System.Text.Json;

namespace BackendLab1.Services
{
    public class OpenRouterService : IOpenRouterService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenRouterService> _logger;

        public OpenRouterService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenRouterService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<GeneratedRecipeDto?> GenerateRecipeAsync(string prompt)
        {
            var model = _configuration["OpenRouter:Model"];
            var apiKey = _configuration["OpenRouter:ApiKey"];

            // Явно указываем полный URL, чтобы избежать проблем со склейкой BaseAddress
            const string url = "https://openrouter.ai/api/v1/chat/completions";

            var systemPrompt = @"You are a helpful assistant that generates recipes in strict JSON format.
Do not output any markdown or text outside the JSON object.
The JSON must match this schema exactly:
{
  ""title"": ""string"",
  ""description"": ""string"",
  ""cooking_time_minutes"": number,
  ""difficulty"": number (1-5),
  ""cuisine_name"": ""string"",
  ""ingredients"": [
    { ""name"": ""string"", ""quantity"": number, ""measurement"": ""GRAMS"" | ""PIECES"" | ""MILLILITERS"" }
  ],
  ""allergens"": [""string""]
}";

            var requestPayload = new
            {
                model = model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = prompt }
                },
                response_format = new { type = "json_object" }
            };

            try
            {
                var jsonContent = JsonSerializer.Serialize(requestPayload);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Создаем запрос вручную, чтобы контролировать заголовки
                using var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = content;

                // Добавляем обязательные заголовки OpenRouter
                request.Headers.Add("Authorization", $"Bearer {apiKey}");
                request.Headers.Add("HTTP-Referer", "https://localhost:7240");
                request.Headers.Add("X-Title", "Recipe Generator Lab");

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"OpenRouter API Error: {response.StatusCode}. Body: {errorBody}");
                    throw new Exception($"OpenRouter API returned {response.StatusCode}: {errorBody}");
                }

                var responseBody = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"OpenRouter Response: {responseBody}"); // Для отладки можно посмотреть ответ

                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;

                if (root.TryGetProperty("choices", out var choices) &&
                    choices.GetArrayLength() > 0 &&
                    choices[0].TryGetProperty("message", out var message) &&
                    message.TryGetProperty("content", out var contentJson))
                {
                    var jsonStr = contentJson.GetString();
                    if (string.IsNullOrEmpty(jsonStr)) return null;

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<GeneratedRecipeDto>(jsonStr, options);
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling OpenRouter API");
                throw;
            }
        }
    }
}