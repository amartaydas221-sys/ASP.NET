using BookStore.Data;
using BookStore.Data.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Quizzes;

public class IndexModel : PageModel
{
    private readonly BookStoreDbContext _context;

    public IndexModel(BookStoreDbContext context)
    {
        _context = context;
    }

    public IList<Quiz> Quizzes { get; private set; } = new List<Quiz>();

    public async Task OnGetAsync()
    {
        Quizzes = await _context.Quizzes
            .Include(quiz => quiz.QuizQuestions)
            .ToListAsync();
    }
}