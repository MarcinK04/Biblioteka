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
            item.Status = status;

            if (status == BorrowStatus.InLibrary)
            {
                item.Book.Stock += item.Quantity;
            }

            _context.SaveChanges();
        }

        return RedirectToAction("BorrowAdmin");
    }

}
