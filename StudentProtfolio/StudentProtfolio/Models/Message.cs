using System.ComponentModel.DataAnnotations;

namespace StudentProtfolio.Models
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        public int StudentId { get; set; }

        [Required(ErrorMessage = "Sender name is required")]
        public string SenderName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string SenderEmail { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Body { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}