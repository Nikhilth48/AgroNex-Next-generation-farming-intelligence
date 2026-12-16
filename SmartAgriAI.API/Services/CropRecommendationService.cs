
using FarmAI.Api.Models;

namespace FarmAI.Api.Services;

public class CropRecommendationService
{
    private readonly List<Crop> _crops = new()
    {
        new Crop("Rice", 5.5, 7.0, "High", "kharif", 120),
        new Crop("Wheat", 6.0, 7.5, "Medium", "rabi", 120),
        new Crop("Corn", 5.8, 7.0, "Medium", "kharif", 90),
        new Crop("Soybean", 6.0, 7.0, "Medium", "kharif", 100),
        new Crop("Potato", 5.0, 6.5, "Medium", "rabi", 90),
        new Crop("Mustard", 6.0, 7.5, "Low", "rabi", 90),
        new Crop("Cotton", 5.5, 8.0, "Medium", "kharif", 160)
    };

    public object GetRecommendations(CropRequest request)
    {
        var recommendations = _crops.Select(crop =>
        {
            double score = 100;

            // Soil pH suitability
            if (request.SoilPh < crop.MinPh ||
                request.SoilPh > crop.MaxPh)
            {
                score -= 20;
            }

            // Season suitability
            if (!string.IsNullOrWhiteSpace(request.Season) &&
                !crop.Season.Equals(
                    request.Season,
                    StringComparison.OrdinalIgnoreCase))
            {
                score -= 30;
            }

            // Crop rotation
            if (request.CropRotationHistory.Any(history =>
                history.Crop.Equals(
                    crop.Name,
                    StringComparison.OrdinalIgnoreCase)))
            {
                score -= 25;
            }

            // Soil moisture suitability (basic rule)
            if (request.SoilMoisture < 20 ||
                request.SoilMoisture > 80)
            {
                score -= 10;
            }

            score = Math.Clamp(score, 0, 100);

            return new
            {
                crop = crop.Name,
                score,
                suitability = score,
                duration = crop.Duration,
                bestSeason = crop.Season,
                waterRequirement = crop.Water,
                reason = "Suitability calculated using soil pH, season, moisture and crop rotation."
            };
        })
        .OrderByDescending(c => c.score)
        .Take(5)
        .ToList();

        return new
        {
            success = true,
            recommendations,
            analysis = new
            {
                soilCondition = new
                {
                    ph = request.SoilPh,
                    moisture = request.SoilMoisture
                },
                rotationAdvice = "Maintain proper crop rotation."
            }
        };
    }

    private class Crop
    {
        public string Name { get; }
        public double MinPh { get; }
        public double MaxPh { get; }
        public string Water { get; }
        public string Season { get; }
        public int Duration { get; }

        public Crop(
            string name,
            double minPh,
            double maxPh,
            string water,
            string season,
            int duration)
        {
            Name = name;
            MinPh = minPh;
            MaxPh = maxPh;
            Water = water;
            Season = season;
            Duration = duration;
        }
    }
}
