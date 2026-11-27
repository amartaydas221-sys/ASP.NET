using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class CoursesController : Controller
    {
        private readonly BookStoreDbContext _context;

        public CoursesController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Recommendations(string? university, string? department, string? semester, int? courseId)
        {
            var uni = university ?? "AIUB";
            var dept = department ?? "CSE";
            var sem = semester ?? "3rd Semester";

            var courses = await _context.Courses
                .Where(c => c.UniversityName == uni && c.DepartmentName == dept && c.Semester == sem)
                .ToListAsync();

            var targetCourseId = courseId ?? courses.FirstOrDefault()?.Id;
            var selectedCourse = targetCourseId.HasValue ? await _context.Courses.FindAsync(targetCourseId.Value) : null;

            var recommendations = targetCourseId.HasValue
                ? await _context.CourseBooks.Include(cb => cb.Book).Where(cb => cb.CourseId == targetCourseId.Value).ToListAsync()
                : new List<CourseBook>();

            var vm = new CourseRecommendationViewModel
            {
                Universities = await _context.Universities.ToListAsync(),
                Departments = await _context.Departments.ToListAsync(),
                Courses = courses,
                SelectedUniversity = uni,
                SelectedDepartment = dept,
                SelectedSemester = sem,
                SelectedCourseId = targetCourseId,
                SelectedCourse = selectedCourse,
                Recommendations = recommendations
            };

            return View(vm);
        }
    }
}