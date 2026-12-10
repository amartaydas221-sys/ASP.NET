using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class WeatherObservation
    {
        [Key]
        public int ObservationId { get; set; }

        public int? AreaId { get; set; }
        public Area? Area { get; set; }

        [Required]
        [StringLength(80)]
        public string Source { get; set; } = "Open-Meteo Dhaka";

        public double RainfallMmPerHour { get; set; }

        public double ForecastNext3HoursMm { get; set; }

        public double TemperatureCelsius { get; set; } = 30.0;

        public double HumidityPercent { get; set; } = 82.0;

        public double WindSpeedKmh { get; set; } = 12.0;

        [StringLength(100)]
        public string WeatherCondition { get; set; } = "Monsoon Shower";

        public bool IsHeavyRainAlert { get; set; }

        public DateTime ObservedAt { get; set; } = DateTime.UtcNow;

        public bool IsSampleData { get; set; }
    }
}
