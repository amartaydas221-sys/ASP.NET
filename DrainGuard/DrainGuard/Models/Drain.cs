using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class Drain
    {
        public int DrainId { get; set; }

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        [Required]
        [StringLength(50)]
        public string ReferenceCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string DrainName { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        [Required]
        [StringLength(60)]
        public string DrainType { get; set; } = "Storm Drain";

        public DrainCondition Condition { get; set; } = DrainCondition.Good;

        [Range(0, 100)]
        public double HealthScore { get; set; } = 70;

        [Range(0, 100)]
        public double BlockageRiskFactor { get; set; } = 30;

        public DateTime? LastInspectionDate { get; set; }

        public DateTime? LastCleanedAt { get; set; }

        public bool IsSampleData { get; set; }

        public ICollection<WaterloggingReport> Reports { get; set; } = new List<WaterloggingReport>();
    }
}
