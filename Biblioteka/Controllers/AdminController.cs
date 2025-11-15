using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteka.Data;
using Biblioteka.Models;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Lista książek
    public IActionResult Books()
    {
        var books = _context.Books.ToList();
        return View(books);
    }

    // Dodawanie książki
    public IActionResult AddBook() => View();

    [HttpPost]
    public IActionResult AddBook(Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return RedirectToAction("Books");
        }
        return View(book);
    }

    // Edycja książki
    public IActionResult EditBook(Guid id)
    {
        var book = _context.Books.Find(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost]
    public IActionResult EditBook(Book book)
    {
        if (ModelState.IsValid)
        {
            book.UpdatedAt = DateTime.Now;
            _context.Books.Update(book);
            _context.SaveChanges();
            return RedirectToAction("Books");
        }
        return View(book);
    }

    // Usuwanie książki
    public IActionResult DeleteBook(Guid id)
    {
        var book = _context.Books.Find(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
        return RedirectToAction("Books");
    }
}
