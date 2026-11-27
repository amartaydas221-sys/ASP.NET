using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class SkillRoadmapViewModel
    {
        public string SelectedCareerRole { get; set; } = "Full Stack .NET Developer";
        public List<RoadmapStageModel> Stages { get; set; } = new List<RoadmapStageModel>();
    }

    public class RoadmapStageModel
    {
        public int StageNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> KeySkills { get; set; } = new List<string>();
        public List<Book> EssentialBooks { get; set; } = new List<Book>();
    }
}