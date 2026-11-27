using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class ReadingTrackerViewModel
    {
        public List<ReadingProgress> ActiveReadings { get; set; } = new List<ReadingProgress>();
        public List<ReadingProgress> CompletedReadings { get; set; } = new List<ReadingProgress>();
        public int TotalHoursReadThisMonth { get; set; }
        public int CurrentReadingStreakDays { get; set; }
    }
}