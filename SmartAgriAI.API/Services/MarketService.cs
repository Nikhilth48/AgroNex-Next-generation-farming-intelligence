
namespace SmartAgriAI.API.Services;

public class MarketService
{
    // Get market prices for crops
    public object GetMarketPrices(string? crop = null)
    {
        try
        {
            var allPrices = new Dictionary<string, MarketPrice>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["Rice"] = new MarketPrice(
                    2150, 1950, 2300, "Quintal",
                    "up", "Azadpur, Delhi", 1900),

                ["Wheat"] = new MarketPrice(
                    2275, 2125, 2450, "Quintal",
                    "stable", "Khanna, Punjab", 2100),

                ["Soybean"] = new MarketPrice(
                    4850, 4500, 5200, "Quintal",
                    "down", "Indore, MP", 5500),

                ["Cotton"] = new MarketPrice(
                    7200, 6800, 7800, "Quintal",
                    "up", "Rajkot, Gujarat", 6500),

                ["Tomato"] = new MarketPrice(
                    1800, 1200, 3500, "Quintal",
                    "volatile", "Kolar, Karnataka", 1500),

                ["Potato"] = new MarketPrice(
                    1100, 900, 1500, "Quintal",
                    "stable", "Agra, UP", 1000)
            };

            // Return a particular crop
            if (!string.IsNullOrWhiteSpace(crop))
            {
                var found = allPrices.FirstOrDefault(item =>
                    item.Key.Contains(
                        crop.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (found.Key != null)
                {
                    return new Dictionary<string, MarketPrice>
                    {
                        [crop] = found.Value
                    };
                }

                return new
                {
                    error = "Crop data not found"
                };
            }

            // Return all crop prices
            return new
            {
                success = true,
                prices = allPrices,
                timestamp = DateTimeOffset.UtcNow.ToString("O")
            };
        }
        catch (Exception error)
        {
            throw new InvalidOperationException(
                $"Failed to fetch market prices: {error.Message}",
                error);
        }
    }

    // Market price model
    public record MarketPrice(
        double Current,
        double Min,
        double Max,
        string Unit,
        string Trend,
        string Mandi,
        double LastYear
    );
}
