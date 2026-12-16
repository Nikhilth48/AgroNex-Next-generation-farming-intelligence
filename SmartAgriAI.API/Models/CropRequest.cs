
namespace SmartAgriAI.API.Models;

public class CropRequest
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public double SoilPh { get; set; }
    public double SoilMoisture { get; set; }

    public Nutrients SoilNutrients { get; set; } = new();

    public string? Season { get; set; }

    public List<RotationHistory> CropRotationHistory { get; set; } = new();
}

public class Nutrients
{
    public double N { get; set; }
    public double P { get; set; }
    public double K { get; set; }
}

public class RotationHistory
{
    public string Crop { get; set; } = "";
}
