using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class StudentDashboardViewModel
    {
        public User Student { get; set; } = null!;
        public List<ReadingProgress> InProgressBooks { get; set; } = new List<ReadingProgress>();
        public List<StudyPlanTask> UpcomingDeadlines { get; set; } = new List<StudyPlanTask>();
        public List<Book> RecommendedSyllabusBooks { get; set; } = new List<Book>();
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }
}