using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class StudyPlannerViewModel
    {
        public StudyPlan? ActivePlan { get; set; }
        public List<StudyPlanTask> WeeklyTasks { get; set; } = new List<StudyPlanTask>();
        public int CompletedTasksCount { get; set; }
        public int PendingTasksCount { get; set; }
        public double CompletionPercentage { get; set; }
    }
}