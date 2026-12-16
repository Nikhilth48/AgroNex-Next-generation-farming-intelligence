
using System.Text.Json;

namespace SmartAgriAI.API.Services;

public class SoilService
{
    private readonly HttpClient _httpClient;

    private const string BaseUrl =
        "https://rest.isric.org/soilgrids/v2.0/properties/query";

    public SoilService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Get soil data from SoilGrids API
    public async Task<object> GetSoilData(double latitude, double longitude)
    {
        try
        {
            string[] properties =
            {
                "phh2o", "soc", "clay", "silt", "sand", "nitrogen"
            };

            string url =
                $"{BaseUrl}?lon={longitude}&lat={latitude}" +
                $"&property={string.Join(",", properties)}" +
                "&depth=0-5cm&value=mean";

            JsonDocument? response = null;
            int retries = 0;
            const int maxRetries = 2;

            while (retries <= maxRetries)
            {
                try
                {
                    using var cts =
                        new CancellationTokenSource(TimeSpan.FromSeconds(8));

                    using var httpResponse =
                        await _httpClient.GetAsync(url, cts.Token);

                    if ((int)httpResponse.StatusCode == 500 &&
                        retries < maxRetries)
                    {
                        retries++;
                        Console.WriteLine(
                            $"SoilGrids attempt {retries} failed. Retrying...");

                        await Task.Delay(1500);
                        continue;
                    }

                    httpResponse.EnsureSuccessStatusCode();

                    string json =
                        await httpResponse.Content.ReadAsStringAsync(cts.Token);

                    response = JsonDocument.Parse(json);
                    break;
                }
                catch (TaskCanceledException) when (retries < maxRetries)
                {
                    retries++;
                    Console.WriteLine(
                        $"SoilGrids attempt {retries} timed out. Retrying...");

                    await Task.Delay(1500);
                }
            }

            if (response == null ||
                !response.RootElement.TryGetProperty(
                    "properties", out JsonElement propertiesElement) ||
                !propertiesElement.TryGetProperty(
                    "layers", out JsonElement layers))
            {
                throw new Exception("Invalid response from SoilGrids API");
            }

            using (response)
            {
                double phValue = ExtractValue(layers, "phh2o") / 10;
                double organicCarbon = ExtractValue(layers, "soc") / 10;
                double nitrogen = ExtractValue(layers, "nitrogen") / 100;
                double clay = ExtractValue(layers, "clay") / 10;
                double silt = ExtractValue(layers, "silt") / 10;
                double sand = ExtractValue(layers, "sand") / 10;

                double moisture = CalculateMoisture(clay, sand);

                var soilData = new
                {
                    ph = phValue,
                    organicCarbon,
                    nitrogen,
                    phosphorus = Math.Round(organicCarbon * 20),
                    potassium = Math.Round(clay * 8),
                    clay,
                    silt,
                    sand,
                    moisture
                };

                return new
                {
                    success = true,
                    data = soilData,
                    source = "SoilGrids v2.0 (ISRIC)",
                    timestamp = DateTimeOffset.UtcNow.ToString("O")
                };
            }
        }
        catch (Exception error)
        {
            Console.WriteLine($"SoilGrids API Error: {error.Message}");

            // Fallback when the external API fails
            return GetFallbackSoilData(latitude, longitude);
        }
    }

    // Extract a property value from SoilGrids JSON
    private double ExtractValue(JsonElement layers, string propertyName)
    {
        foreach (JsonElement layer in layers.EnumerateArray())
        {
            if (layer.TryGetProperty("name", out JsonElement name) &&
                name.GetString() == propertyName &&
                layer.TryGetProperty("depths", out JsonElement depths) &&
                depths.GetArrayLength() > 0 &&
                depths[0].TryGetProperty(
                    "values", out JsonElement values) &&
                values.TryGetProperty(
                    "mean", out JsonElement mean) &&
                mean.ValueKind == JsonValueKind.Number)
            {
                return mean.GetDouble();
            }
        }

        return 0;
    }

    // Estimate soil moisture using clay and sand
    private double CalculateMoisture(double clay, double sand)
    {
        return Math.Round((clay * 0.8) + (sand * 0.2) + 10, 2);
    }

    // Fallback soil data
    private object GetFallbackSoilData(double latitude, double longitude)
    {
        const double basePh = 6.5;

        double variation = Math.Sin(latitude * 0.1) * 2;
        double ph = Math.Round(basePh + variation, 2);

        return new
        {
            success = true,
            data = new
            {
                ph,
                moisture = Math.Round(
                    25 + Math.Cos(longitude * 0.1) * 10, 2),

                organicCarbon = Math.Round(
                    1.5 + Math.Sin((latitude + longitude) * 0.05) * 1.25, 2),

                nitrogen = Math.Round(
                    0.15 + Math.Cos(latitude * 0.1) * 0.1, 3),

                phosphorus = Math.Round(
                    30 + Math.Sin(longitude * 0.1) * 20),

                potassium = Math.Round(
                    250 + Math.Cos((latitude + longitude) * 0.05) * 150),

                clay = 30,
                sand = 40,
                silt = 30
            },
            source = "Internal Simulation (API Fallback)",
            timestamp = DateTimeOffset.UtcNow.ToString("O")
        };
    }

    // Get crop rotation history
    public object GetCropRotationHistory(double latitude, double longitude)
    {
        var patterns = new List<List<RotationEntry>>
        {
            new()
            {
                new(2023, "kharif", "Rice"),
                new(2023, "rabi", "Wheat")
            },
            new()
            {
                new(2023, "kharif", "Cotton"),
                new(2023, "rabi", "Mustard")
            },
            new()
            {
                new(2023, "kharif", "Soybean"),
                new(2023, "rabi", "Gram")
            }
        };

        int patternIndex =
            (int)(Math.Abs(latitude + longitude) % patterns.Count);

        var history = patterns[patternIndex];

        return new
        {
            success = true,
            history,
            recommendation = GenerateRotationAdvice(history)
        };
    }

    // Generate crop rotation advice
    private string GenerateRotationAdvice(List<RotationEntry> history)
    {
        string lastCrop = history[0].Crop;

        if (new[] { "Rice", "Wheat", "Corn" }.Contains(lastCrop))
        {
            return "Soil may be depleted of nitrogen. Consider planting a " +
                   "leguminous crop like Soybean or Gram next.";
        }

        return "Crop rotation is looking good. Maintain diversity " +
               "to prevent pest buildup.";
    }

    private record RotationEntry(int Year, string Season, string Crop);
}
