using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class MaterialHubViewModel
    {
        public List<StudyMaterial> Materials { get; set; } = new List<StudyMaterial>();
        public string? SelectedSubject { get; set; }
        public string? SelectedMaterialType { get; set; }
        public string? SearchTerm { get; set; }
    }
}