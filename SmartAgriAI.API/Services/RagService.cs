
using System.Net;
using System.Text;
using System.Text.Json;

namespace SmartAgriAI.API.Services;

public class RagService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    private const string Model = "gemini-2.5-flash";

    public RagService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    // Agricultural knowledge base
    private readonly List<KnowledgeItem> _knowledgeBase = new()
    {
        new(
            "Nitrogen Management",
            "Nitrogen (N) is crucial for leaf growth. Deficiency causes " +
            "yellowing of leaves. To add nitrogen: use Urea (46% N), DAP, " +
            "or organic sources like Vermicompost and Neem Cake. " +
            "Leguminous crops like Pulses/Soybean also fix nitrogen naturally."
        ),

        new(
            "pH Correction",
            "Optimal pH is 6.0-7.0. For acidic soil (pH below 5.5), " +
            "apply Lime. For alkaline soil (pH above 8.0), apply Gypsum " +
            "or increase organic matter like green manure."
        ),

        new(
            "Rice Farming",
            "Requires clayey soil, standing water, and pH 5.5-7.0. " +
            "Fertilizer: 120:60:40 NPK. Common disease: Blast and Blight. " +
            "Water management is key."
        ),

        new(
            "Wheat Farming",
            "Requires cool climate, loamy soil, pH 6.0-7.5. " +
            "Needs 4-6 irrigations. Fertilizer: 120:50:40 NPK. " +
            "Common disease: Rust."
        ),

        new(
            "Organic Pesticides",
            "For pests like aphids/mites, use Neem Oil (5ml/L) or " +
            "Dashparni Ark. Trichoderma viride is excellent for " +
            "controlling soil-borne fungal diseases."
        )
    };

    // CHATBOT: Generate an agricultural AI response
    public async Task<string> GetChatResponseAsync(
        string message,
        object? contextData,
        string language = "en")
    {
        try
        {
            string apiKey = GetApiKey();

            string relevantKnowledge = GetRelevantKnowledge(message);

            string soil = GetContextSection(contextData, "soil");
            string weather = GetContextSection(contextData, "weather");
            string market = GetContextSection(contextData, "market");

            string responseLanguage = language switch
            {
                "hi" => "Hindi",
                "pa" => "Punjabi",
                _ => "English"
            };

            string systemPrompt = $@"
You are Smart Crop Advisor, an expert AI agricultural consultant.

Use the provided context to answer the farmer's query precisely.

Reply in {responseLanguage}.

CONTEXT (KNOWLEDGE BASE & LIVE DATA):

Soil:
{soil}

Weather:
{weather}

Market:
{market}

Expert Knowledge:
{(string.IsNullOrWhiteSpace(relevantKnowledge)
    ? "Standard agricultural practices"
    : relevantKnowledge)}

INSTRUCTIONS:
1. Provide actionable steps.
2. Explain fertilizer and pesticide recommendations carefully.
3. If Hinglish/Hindi, use simple and friendly language.
4. Mention specific remedies for identified problems.
5. Do not invent live weather or market information.
";

            string result = await GenerateContentWithRetryAsync(
                apiKey,
                systemPrompt + "\n\nFarmer's Question:\n" + message
            );

            return result;
        }
        catch (Exception error)
        {
            Console.WriteLine("RAG Error: " + error.Message);

            return GetFallbackResponse(language);
        }
    }

    // Find relevant agricultural knowledge
    private string GetRelevantKnowledge(string message)
    {
        var relevant = _knowledgeBase
            .Where(item =>
            {
                string[] words = message.ToLower()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                return words.Any(word =>
                    item.Topic.Contains(
                        word, StringComparison.OrdinalIgnoreCase) ||
                    item.Content.Contains(
                        word, StringComparison.OrdinalIgnoreCase));
            })
            .Select(item => item.Content);

        return string.Join("\n\n", relevant);
    }

    // Read soil, weather and market context
    private string GetContextSection(
        object? contextData,
        string section)
    {
        if (contextData == null)
            return "Data not available";

        try
        {
            string json = JsonSerializer.Serialize(contextData);

            using JsonDocument document = JsonDocument.Parse(json);

            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (property.Name.Equals(
                    section, StringComparison.OrdinalIgnoreCase))
                {
                    return property.Value.ToString();
                }
            }
        }
        catch
        {
            // Return unavailable if context cannot be read
        }

        return "Data not available";
    }

    // Gemini API request with retry handling
    private async Task<string> GenerateContentWithRetryAsync(
        string apiKey,
        string prompt)
    {
        string model = _configuration["Gemini:Model"] ?? Model;

        string url =
            $"https://generativelanguage.googleapis.com/v1beta/models/" +
            $"{model}:generateContent?key={Uri.EscapeDataString(apiKey)}";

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
                temperature = 0.3
            }
        };

        for (int attempt = 1; attempt <= 3; attempt++)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post, url);

            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            using var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();

                using JsonDocument document = JsonDocument.Parse(json);

                if (document.RootElement.TryGetProperty(
                    "candidates", out JsonElement candidates) &&
                    candidates.GetArrayLength() > 0)
                {
                    var parts = candidates[0]
                        .GetProperty("content")
                        .GetProperty("parts");

                    string answer = string.Join(
                        "\n",
                        parts.EnumerateArray()
                            .Where(p => p.TryGetProperty(
                                "text", out _))
                            .Select(p => p.GetProperty("text").GetString())
                    );

                    if (!string.IsNullOrWhiteSpace(answer))
                        return answer;
                }

                throw new Exception("Gemini returned an empty response.");
            }

            bool retryable =
                response.StatusCode == HttpStatusCode.ServiceUnavailable ||
                response.StatusCode == HttpStatusCode.TooManyRequests;

            if (retryable && attempt < 3)
            {
                await Task.Delay(1500);
                continue;
            }

            string errorBody =
                await response.Content.ReadAsStringAsync();

            throw new Exception(
                $"Gemini API error {(int)response.StatusCode}: {errorBody}");
        }

        throw new Exception("Gemini request failed after retries.");
    }

    // Fallback chatbot response
    private string GetFallbackResponse(string language)
    {
        if (language == "hi")
        {
            return "क्षमा करें, AI Advisor अभी व्यस्त है। सामान्य सलाह: " +
                   "अपनी मिट्टी का pH 6.5 रखें और नाइट्रोजन के लिए " +
                   "जैविक खाद का उपयोग करें।";
        }

        if (language == "pa")
        {
            return "ਮਾਫ਼ ਕਰਨਾ, AI Advisor ਇਸ ਸਮੇਂ ਵਿਅਸਤ ਹੈ। " +
                   "ਆਪਣੀ ਮਿੱਟੀ ਦਾ pH ਲਗਭਗ 6.5 ਰੱਖੋ ਅਤੇ " +
                   "ਨਾਈਟ੍ਰੋਜਨ ਲਈ ਜੈਵਿਕ ਖਾਦ ਵਰਤੋ।";
        }

        return "I'm sorry, the AI Advisor is currently busy. " +
               "General advice: Keep soil pH around 6.5 and " +
               "use organic fertilizers for nitrogen.";
    }

    // DISEASE IMAGE ANALYSIS using Gemini Vision
    public async Task<object> DetectDiseaseAsync(
        byte[] imageBytes,
        string mimeType = "image/jpeg",
        string language = "en")
    {
        try
        {
            string apiKey = GetApiKey();

            string prompt =
                "Identify the crop disease in this image and provide " +
                "specific organic and chemical remedies. " +
                "Reply in simple terms. Language: " +
                (language == "hi" ? "Hindi" :
                 language == "pa" ? "Punjabi" : "English");

            string base64Image = Convert.ToBase64String(imageBytes);

            string model = _configuration["Gemini:Model"] ?? Model;

            string url =
                $"https://generativelanguage.googleapis.com/v1beta/models/" +
                $"{model}:generateContent?key={Uri.EscapeDataString(apiKey)}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt },
                            new
                            {
                                inline_data = new
                                {
                                    mime_type = mimeType,
                                    data = base64Image
                                }
                            }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.3
                }
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post, url);

            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            using var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            using JsonDocument document = JsonDocument.Parse(json);

            string analysis = document.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "No analysis available.";

            return new
            {
                aiAnalysis = analysis,
                success = true
            };
        }
        catch (Exception error)
        {
            Console.WriteLine("Vision Error: " + error.Message);

            return new
            {
                disease = "Image Analysis Failed",
                success = false
            };
        }
    }

    private string GetApiKey()
    {
        return _configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API key is missing. Configure Gemini:ApiKey.");
    }

    private record KnowledgeItem(string Topic, string Content);
}
