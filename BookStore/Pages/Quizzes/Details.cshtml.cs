using BookStore.Data;
using BookStore.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Quizzes;

public class DetailsModel : PageModel
{
    private readonly BookStoreDbContext _context;

    public DetailsModel(BookStoreDbContext context)
    {
        _context = context;
    }

    public Quiz? Quiz { get; private set; }

    public ICollection<QuizQuestion> Questions { get; private set; } =
        new List<QuizQuestion>();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Quiz = await _context.Quizzes
            .Include(quiz => quiz.QuizQuestions)
            .FirstOrDefaultAsync(quiz => quiz.Id == id);

        if (Quiz is null)
        {
            return NotFound();
        }

        Questions = Quiz.QuizQuestions;

        return Page();
    }
}