using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteka.Data;
using Biblioteka.Models;

[AdminOnly]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Books()
    {
        var books = _context.Books.ToList();
        return View(books);
    }

    [HttpGet]
    public IActionResult AddBook()
    {
        return View("BookForm", new Book());
    }

    [HttpGet]
    public IActionResult EditBook(Guid id)
    {
        var book = _context.Books.FirstOrDefault(x => x.Id == id);
        if (book == null)
            return NotFound();

        return View("BookForm", book);
    }

    [HttpPost]
    public IActionResult SaveBook(Book model)
    {
        if (!ModelState.IsValid)
            return View("BookForm", model);

        if (model.Id == Guid.Empty)
        {
            model.Id = Guid.NewGuid();
            model.CreatedAt = DateTime.Now;
            _context.Books.Add(model);
        }
        else
        {
            var existing = _context.Books.FirstOrDefault(x => x.Id == model.Id);
            if (existing == null)
                return NotFound();

            existing.Title = model.Title;
            existing.Author = model.Author;
            existing.Genre = model.Genre;
            existing.Description = model.Description;
            existing.IsAvailable = model.IsAvailable;
            existing.UpdatedAt = DateTime.Now;
        }

        _context.SaveChanges();

        return RedirectToAction("Books");
    }

    [HttpGet]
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