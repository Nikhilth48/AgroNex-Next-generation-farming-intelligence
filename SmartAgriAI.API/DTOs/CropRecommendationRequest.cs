
namespace SmartAgriAI.API.DTOs
{
    public class CropRecommendationRequest
    {
        public double Nitrogen { get; set; }
        public double Phosphorus { get; set; }
        public double Potassium { get; set; }

        public double Temperature { get; set; }
        public double Humidity { get; set; }

        public double PH { get; set; }
        public double Rainfall { get; set; }
    }
}
