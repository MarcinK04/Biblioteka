using Biblioteka.Data;
using Biblioteka.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

public class EmployeeController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmployeeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Employee" && role != "Admin")
        {
            context.Result = new RedirectToActionResult("Login", "Home", null);
        }
        base.OnActionExecuting(context);
    }

    public IActionResult Stock()
    {
        var books = _context.Books
            .Include(b => b.Author)
            .ToList();

        return View(books);
    }

    [HttpPost]
    public IActionResult UpdateStock(Guid id, int stock)
    {
        var book = _context.Books.Find(id);
        book.Stock = stock;
        _context.SaveChanges();
        return RedirectToAction("Stock");
    }
    public IActionResult BorrowAdmin()
    {
        var borrows = _context.BorrowItems
            .Include(bi => bi.Book)
            .Include(bi => bi.Borrow)
            .ThenInclude(b => b.User)
            .OrderByDescending(bi => bi.Borrow.BorrowDate)
            .ToList();

        return View(borrows);
    }

    [HttpPost]
    public IActionResult UpdateBorrowStatus(Guid borrowItemId, BorrowStatus status)
    {
        var item = _context.BorrowItems
            .Include(bi => bi.Book)
            .FirstOrDefault(bi => bi.Id == borrowItemId);

        if (item != null)
        {
            if (item.Status == BorrowStatus.Returned && status != BorrowStatus.Returned)
            {
                TempData["Error"] = "Cannot change status of returned book.";
                return RedirectToAction("BorrowAdmin");
            }

            if (item.Status != BorrowStatus.Borrowed && status == BorrowStatus.Borrowed)
            {
                item.Book.Stock -= item.Quantity;
            }
            else if (item.Status == BorrowStatus.Borrowed && status == BorrowStatus.Returned)
            {
                item.Book.Stock += item.Quantity;
            }

            item.Status = status;
            _context.SaveChanges();
        }

        return RedirectToAction("BorrowAdmin");
    }
    public IActionResult Panel()
    {
        return View();
    }
    public IActionResult Readers()
    {
        var readers = _context.Users
            .Where(u => u.Role == UserRole.User)
            .ToList();

        return View(readers);
    }

    public IActionResult BlockReader(Guid id)
    {
        var user = _context.Users.Find(id);
        if (user != null)
        {
            user.IsApproved = false;
            _context.SaveChanges();
        }
        return RedirectToAction("Readers");
    }

    public IActionResult DeleteReader(Guid id)
    {
        var user = _context.Users.Find(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
        return RedirectToAction("Readers");
    }

}
