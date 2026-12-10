using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class Area
    {
        public int AreaId { get; set; }

        [Required]
        [StringLength(100)]
        public string AreaName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ZoneName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CityCorporation { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string WardNumber { get; set; } = string.Empty;

        public double CenterLatitude { get; set; }

        public double CenterLongitude { get; set; }

        [Range(0, 100)]
        public double PublicImportanceBaseline { get; set; } = 60;

        public bool IsActive { get; set; } = true;

        public bool IsSampleData { get; set; }

        public ICollection<Drain> Drains { get; set; } = new List<Drain>();
        public ICollection<WaterloggingReport> Reports { get; set; } = new List<WaterloggingReport>();
    }
}
