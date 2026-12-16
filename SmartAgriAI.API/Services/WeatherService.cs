
namespace SmartAgriAI.API.Services;

public class WeatherService
{
    // Get weather data using latitude and longitude
    public object GetWeatherData(double latitude, double longitude)
    {
        try
        {
            // Mock weather data for demonstration
            var currentWeather = GenerateCurrentWeather(latitude, longitude);

            var forecast = GenerateForecast(7);

            return new
            {
                success = true,
                current = currentWeather,
                forecast = forecast,
                timestamp = DateTimeOffset.UtcNow.ToString("O")
            };
        }
        catch (Exception error)
        {
            throw new InvalidOperationException(
                $"Failed to fetch weather data: {error.Message}", error);
        }
    }

    // Generate current weather
    private object GenerateCurrentWeather(double latitude, double longitude)
    {
        string season = GetSeason(latitude);

        double baseTemp = season switch
        {
            "winter" => 20,
            "summer" => 35,
            _ => 28
        };

        return new
        {
            temperature = Math.Round(
                baseTemp + (Random.Shared.NextDouble() - 0.5) * 10, 1),

            humidity = Random.Shared.Next(50, 81),

            precipitation = Math.Round(
                Random.Shared.NextDouble() * 10, 1),

            windSpeed = Math.Round(
                5 + Random.Shared.NextDouble() * 15, 1),

            condition = GetRandomCondition(),

            season = season
        };
    }

    // Generate 7-day weather forecast
    private List<object> GenerateForecast(int days)
    {
        var forecast = new List<object>();

        DateTime today = DateTime.Today;

        for (int i = 0; i < days; i++)
        {
            DateTime date = today.AddDays(i);

            double precipitation =
                Random.Shared.NextDouble() > 0.7
                    ? Math.Round(Random.Shared.NextDouble() * 15, 1)
                    : 0;

            forecast.Add(new
            {
                date = date.ToString("yyyy-MM-dd"),

                minTemp = Math.Round(
                    18 + Random.Shared.NextDouble() * 8, 1),

                maxTemp = Math.Round(
                    28 + Random.Shared.NextDouble() * 8, 1),

                humidity = Random.Shared.Next(40, 81),

                precipitation = precipitation,

                condition = GetRandomCondition(),

                windSpeed = Math.Round(
                    5 + Random.Shared.NextDouble() * 15, 1)
            });
        }

        return forecast;
    }

    // Determine season based on latitude and current month
    private string GetSeason(double latitude)
    {
        int month = DateTime.Now.Month - 1;

        // Northern regions
        if (latitude > 20)
        {
            if (month >= 2 && month <= 5)
                return "summer";

            if (month >= 6 && month <= 9)
                return "monsoon";

            if (month >= 10 && month <= 11)
                return "autumn";

            return "winter";
        }
        else
        {
            // Southern regions
            if (month >= 3 && month <= 5)
                return "summer";

            if (month >= 6 && month <= 9)
                return "monsoon";

            return "winter";
        }
    }

    // Generate random weather condition
    private string GetRandomCondition()
    {
        string[] conditions =
        {
            "sunny",
            "partly-cloudy",
            "cloudy",
            "rainy",
            "stormy"
        };

        int index = Random.Shared.Next(conditions.Length);

        return conditions[index];
    }
}
