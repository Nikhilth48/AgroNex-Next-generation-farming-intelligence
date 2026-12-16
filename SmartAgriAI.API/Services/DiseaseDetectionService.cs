
namespace SmartAgriAI.API.Services;

public class DiseaseDetectionService
{
    // Simulated disease detection (not a trained AI model)
    public Task<object> DetectDiseaseAsync(string imagePath)
    {
        try
        {
            // Original JavaScript uses mocked image statistics:
            // all three channel means are 128.
            var imageStats = new ImageStatistics(128, 128, 128);

            var diseaseResult = SimulateDiseaseDetection(imageStats);

            var recommendations = GetTreatmentRecommendations(
                diseaseResult.Disease,
                diseaseResult.Crop
            );

            object result = new
            {
                success = true,
                detection = diseaseResult,
                confidence = diseaseResult.Confidence,
                recommendations,
                timestamp = DateTimeOffset.UtcNow.ToString("O")
            };

            return Task.FromResult(result);
        }
        catch (Exception error)
        {
            throw new InvalidOperationException(
                $"Disease detection failed: {error.Message}", error);
        }
    }

    // Simulate disease detection
    private DiseaseResult SimulateDiseaseDetection(ImageStatistics imageStats)
    {
        var commonDiseases = new List<DiseaseInfo>
        {
            new(
                "Rice",
                "Blast",
                0.85,
                new List<string>
                {
                    "Lesions on leaves",
                    "Spindle-shaped spots",
                    "Brown borders"
                }
            ),

            new(
                "Rice",
                "Brown Spot",
                0.75,
                new List<string>
                {
                    "Brown circular spots",
                    "Yellowing leaves"
                }
            ),

            new(
                "Wheat",
                "Rust",
                0.80,
                new List<string>
                {
                    "Orange pustules",
                    "Yellow streaks on leaves"
                }
            ),

            new(
                "Tomato",
                "Early Blight",
                0.90,
                new List<string>
                {
                    "Brown spots with rings",
                    "Yellow halos",
                    "Leaf defoliation"
                }
            ),

            new(
                "Potato",
                "Late Blight",
                0.88,
                new List<string>
                {
                    "Water-soaked lesions",
                    "White fungal growth",
                    "Rapid leaf death"
                }
            )
        };

        // Random selection for demonstration
        var detected = commonDiseases[
            Random.Shared.Next(commonDiseases.Count)
        ];

        return new DiseaseResult
        {
            Disease = detected.Disease,
            Crop = detected.Crop,
            Confidence = detected.Confidence,
            Symptoms = detected.Symptoms,
            Severity = DetermineSeverity()
        };
    }

    // Determine disease severity
    private string DetermineSeverity()
    {
        string[] severities =
        {
            "mild",
            "moderate",
            "severe"
        };

        return severities[Random.Shared.Next(severities.Length)];
    }

    // Treatment recommendations
    private object GetTreatmentRecommendations(string disease, string crop)
    {
        var treatments = new Dictionary<string, TreatmentInfo>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["Blast"] = new(
                "Apply Tricyclazole or Azoxystrobin fungicide",
                "Use resistant varieties, avoid excessive nitrogen",
                "Maintain proper spacing, ensure good drainage",
                "Neem oil spray, copper-based fungicides"
            ),

            ["Brown Spot"] = new(
                "Apply Mancozeb or Propiconazole",
                "Use certified seeds, maintain soil fertility",
                "Crop rotation, remove infected plant debris",
                "Bordeaux mixture, biological control agents"
            ),

            ["Rust"] = new(
                "Apply Propiconazole or Tebuconazole",
                "Plant resistant varieties, early sowing",
                "Avoid late planting, remove volunteer plants",
                "Sulfur dust, neem-based treatments"
            ),

            ["Early Blight"] = new(
                "Apply Chlorothalonil or Mancozeb",
                "Use disease-free seeds, proper spacing",
                "Mulching, crop rotation, avoid overhead irrigation",
                "Copper fungicides, biological control"
            ),

            ["Late Blight"] = new(
                "Apply Metalaxyl or Dimethomorph immediately",
                "Use certified seed tubers, avoid excess moisture",
                "Proper spacing, good ventilation, remove infected plants",
                "Copper-based fungicides before infection"
            )
        };

        if (treatments.TryGetValue(disease, out var treatment))
        {
            return treatment;
        }

        return new TreatmentInfo(
            "Consult local agricultural extension officer",
            "Practice good crop management",
            "Maintain field hygiene and proper spacing",
            "Use organic fungicides as per recommendation"
        );
    }

    // Internal data models
    private record ImageStatistics(
        double RedMean,
        double GreenMean,
        double BlueMean
    );

    private record DiseaseInfo(
        string Crop,
        string Disease,
        double Confidence,
        List<string> Symptoms
    );

    private class DiseaseResult
    {
        public string Disease { get; set; } = "";
        public string Crop { get; set; } = "";
        public double Confidence { get; set; }
        public List<string> Symptoms { get; set; } = new();
        public string Severity { get; set; } = "";
    }

    private record TreatmentInfo(
        string Immediate,
        string Preventive,
        string Cultural,
        string Organic
    );
}
