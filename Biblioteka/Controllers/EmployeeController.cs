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
}
