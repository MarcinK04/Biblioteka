using Biblioteka.Data;
using Microsoft.AspNetCore.Mvc;

public class SearchController : Controller
{
    private readonly ApplicationDbContext _context;

    public SearchController(ApplicationDbContext context)
    {
        _context = context;
    }

    private Guid GetUserId() =>
        Guid.Parse(HttpContext.Session.GetString("UserId"));

    public IActionResult History()
    {
        var userId = GetUserId();

        var history = _context.SearchHistories
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToList();

        return View(history);
    }

    public IActionResult Repeat(string query)
    {
        return RedirectToAction("Shop", "Home", new { query, fromHistory = true });
    }
}
