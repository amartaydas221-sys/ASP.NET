using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class WaterloggingRiskPrediction
    {
        [Key]
        public int PredictionId { get; set; }

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        public int? DrainId { get; set; }
        public Drain? Drain { get; set; }

        [Range(0, 100)]
        public double RiskScore { get; set; }

        public RiskLevel RiskLevel { get; set; } = RiskLevel.Medium;

        public double RainfallContribution { get; set; }

        public double HistoricalDensityContribution { get; set; }

        public double DrainHealthContribution { get; set; }

        public double ActiveIncidentsContribution { get; set; }

        [StringLength(600)]
        public string Explanation { get; set; } = string.Empty;

        public DateTime PredictedAt { get; set; } = DateTime.UtcNow;

        public DateTime ValidUntil { get; set; } = DateTime.UtcNow.AddHours(3);

        public bool IsSampleData { get; set; }
    }
}
