using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class CleaningTeam
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [StringLength(120)]
        public string TeamName { get; set; } = string.Empty;

        public string? SupervisorId { get; set; }
        public ApplicationUser? Supervisor { get; set; }

        [Required]
        [StringLength(30)]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string AssignedZone { get; set; } = "Dhaka North & South";

        [StringLength(40)]
        public string? VehicleCode { get; set; }

        public CrewAvailabilityStatus AvailabilityStatus { get; set; } = CrewAvailabilityStatus.Available;

        [Range(1, 25)]
        public int CapacityPerShift { get; set; } = 4;

        public bool IsActive { get; set; } = true;

        public bool IsSampleData { get; set; }

        public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
        public ICollection<CleaningTask> Tasks { get; set; } = new List<CleaningTask>();
    }
}
