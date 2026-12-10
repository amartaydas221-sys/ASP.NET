using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class RiskUpdateLog
    {
        [Key]
        public int LogId { get; set; }

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        public double PreviousRiskScore { get; set; }

        public double NewRiskScore { get; set; }

        [Required]
        [StringLength(200)]
        public string TriggerEvent { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
