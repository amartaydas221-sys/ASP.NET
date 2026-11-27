using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentProtfolio.Data;

namespace StudentProtfolio.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly StudentPortfolioDbContext _context;

        public BaseController(StudentPortfolioDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            int studentId = 1; // Default
            if (context.RouteData.Values.TryGetValue("id", out var idVal) && int.TryParse(idVal?.ToString(), out int parsedId))
            {
                studentId = parsedId;
            }

            var student = _context.Students.Find(studentId) ?? _context.Students.FirstOrDefault();

            if (student != null)
            {
                ViewBag.ActiveStudentId = student.StudentId;
                ViewBag.StudentName = student.FullName;
                ViewBag.StudentTitle = student.Title;
                ViewBag.StudentEmail = student.Email;
            }

            base.OnActionExecuting(context);
        }
    }
}