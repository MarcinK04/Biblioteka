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
        var vm = new BookViewModel();
        return View("BookForm", vm);
    }

    [HttpGet]
    public IActionResult EditBook(Guid id)
    {
        var book = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Publisher)
            .FirstOrDefault(b => b.Id == id);

        if (book == null)
            return NotFound();

        var vm = new BookViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Description = book.Description,
            AuthorId = book.AuthorId,
            GenreId = book.GenreId,
            PublisherId = book.PublisherId,
            IsAvailable = book.IsAvailable
        };

        LoadDropdowns();
        return View("BookForm", vm);
    }

    [HttpPost]
    public IActionResult SaveBook(BookViewModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadDropdowns();
            return View("BookForm", model);
        }

        // Nowy autor
        if (!string.IsNullOrWhiteSpace(model.NewAuthor))
        {
            var author = _context.Authors
                .FirstOrDefault(a => a.FullName.ToLower() == model.NewAuthor.Trim().ToLower());
            if (author == null)
            {
                author = new Author { Id = Guid.NewGuid(), FullName = model.NewAuthor.Trim() };
                _context.Authors.Add(author);
                _context.SaveChanges();
            }
            model.AuthorId = author.Id;
        }

        // Nowy wydawca
        if (!string.IsNullOrWhiteSpace(model.NewPublisher))
        {
            var publisher = _context.Publishers
                .FirstOrDefault(p => p.Name.ToLower() == model.NewPublisher.Trim().ToLower());
            if (publisher == null)
            {
                publisher = new Publisher
                {
                    Id = Guid.NewGuid(),
                    Name = model.NewPublisher.Trim(),
                    Address = model.NewPublisherAddress?.Trim()
                };
                _context.Publishers.Add(publisher);
                _context.SaveChanges();
            }
            model.PublisherId = publisher.Id;
        }

        if (!string.IsNullOrWhiteSpace(model.NewCategory))
        {
            var category = _context.Genres
                .FirstOrDefault(c => c.Name.ToLower() == model.NewCategory.Trim().ToLower());
            if (category == null)
            {
                category = new Genre { Id = Guid.NewGuid(), Name = model.NewCategory.Trim() };
                _context.Genres.Add(category);
                _context.SaveChanges();
            }
            model.GenreId = category.Id;
        }

        Book book;
        if (model.Id == Guid.Empty)
        {
            book = new Book
            {
                Id = Guid.NewGuid(),
                Title = model.Title,
                Description = model.Description,
                AuthorId = model.AuthorId.Value,
                PublisherId = model.PublisherId.Value,
                GenreId = model.GenreId.Value,
                IsAvailable = model.IsAvailable,
                CreatedAt = DateTime.Now
            };
            _context.Books.Add(book);
        }
        else
        {
            book = _context.Books.FirstOrDefault(b => b.Id == model.Id);
            if (book == null) return NotFound();

            book.Title = model.Title;
            book.Description = model.Description;
            book.AuthorId = model.AuthorId.Value;
            book.PublisherId = model.PublisherId.Value;
            book.GenreId = model.GenreId.Value;
            book.IsAvailable = model.IsAvailable;
            book.UpdatedAt = DateTime.Now;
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
