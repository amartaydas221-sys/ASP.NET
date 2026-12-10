using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class TaskImage
    {
        [Key]
        public int ImageId { get; set; }

        public int TaskId { get; set; }
        public CleaningTask? Task { get; set; }

        [Required]
        [StringLength(300)]
        public string ImagePath { get; set; } = string.Empty;

        public TaskImageType ImageType { get; set; } = TaskImageType.After;

        [StringLength(200)]
        public string? Caption { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
