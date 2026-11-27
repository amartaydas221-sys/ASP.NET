using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class CourseRecommendationViewModel
    {
        public List<University> Universities { get; set; } = new List<University>();
        public List<Department> Departments { get; set; } = new List<Department>();
        public List<Course> Courses { get; set; } = new List<Course>();

        public string SelectedUniversity { get; set; } = "AIUB";
        public string SelectedDepartment { get; set; } = "CSE";
        public string SelectedSemester { get; set; } = "3rd Semester";
        public int? SelectedCourseId { get; set; }

        public Course? SelectedCourse { get; set; }
        public List<CourseBook> Recommendations { get; set; } = new List<CourseBook>();
    }
}