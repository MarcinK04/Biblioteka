using Biblioteka.Data;
using Biblioteka.Enums;
using Biblioteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }
    public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
    {
        var role = HttpContext.Session.GetString("UserRole");

        if (string.IsNullOrEmpty(role) || role != UserRole.Admin.ToString())
        {
            context.Result = new RedirectToActionResult("Login", "Home", null);
            return;
        }

        base.OnActionExecuting(context);
    }

    [HttpGet]
    public IActionResult Books()
    {
        var books = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Publisher)
            .ToList();

        return View(books);
    }

    [HttpGet]
    public IActionResult AddBook()
    {
        LoadDropdowns();
        return View("BookForm", new Book());
    }

    [HttpGet]
    public IActionResult EditBook(Guid id)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound();

        LoadDropdowns();
        return View("BookForm", book);
    }

    [HttpPost]
    public IActionResult SaveBook(Book model)
    {
        if (!ModelState.IsValid)
        {
            LoadDropdowns();
            return View("BookForm", model);
        }

        if (model.Id == Guid.Empty)
        {
            model.CreatedAt = DateTime.Now;
            _context.Books.Add(model);
        }
        else
        {
            var existing = _context.Books.FirstOrDefault(b => b.Id == model.Id);
            if (existing == null)
                return NotFound();

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.AuthorId = model.AuthorId;
            existing.GenreId = model.GenreId;
            existing.PublisherId = model.PublisherId;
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

    private void LoadDropdowns()
    {
        ViewBag.Authors = new SelectList(_context.Authors, "Id", "FullName");
        ViewBag.Categories = new SelectList(_context.Genres, "Id", "Name");
        ViewBag.Publishers = new SelectList(_context.Publishers, "Id", "Name");
    }
}
