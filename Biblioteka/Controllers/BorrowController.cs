using Biblioteka.Data;
using Biblioteka.Models;
using Biblioteka.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class BorrowController : Controller
{
    private readonly ApplicationDbContext _context;

    public BorrowController(ApplicationDbContext context)
    {
        _context = context;
    }

    private Guid GetUserId() => Guid.Parse(HttpContext.Session.GetString("UserId"));

    public IActionResult Index()
    {
        var userId = GetUserId();

        var borrows = _context.Borrows
            .Include(b => b.BorrowItems)
            .ThenInclude(bi => bi.Book)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BorrowDate)
            .ToList();

        return View(borrows);
    }
    public IActionResult Admin()
    {
        var borrows = _context.BorrowItems
            .Include(bi => bi.Book)
            .Include(bi => bi.Borrow)
            .ThenInclude(b => b.User)
            .ToList();

        return View(borrows);
    }
    public IActionResult BorrowFromCart()
    {
        var userId = GetUserId();

        var cart = _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Book)
            .FirstOrDefault(c => c.UserId == userId);

        if (cart == null || !cart.CartItems.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Shop", "Home");
        }

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            var borrow = new Borrow
            {
                UserId = userId,
                BorrowDate = DateTime.Now
            };
            _context.Borrows.Add(borrow);
            _context.SaveChanges();

            foreach (var item in cart.CartItems)
            {
                if (item.Book.Stock < item.Quantity)
                {
                    TempData["Error"] = $"Not enough stock for {item.Book.Title}";
                    return RedirectToAction("Index", "Cart");
                }

                item.Book.Stock -= item.Quantity;

                _context.BorrowItems.Add(new BorrowItem
                {
                    BorrowId = borrow.Id,
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    Status = BorrowStatus.Pending
                });
            }

            _context.CartItems.RemoveRange(cart.CartItems);
            _context.SaveChanges();
            transaction.Commit();

            TempData["Success"] = "Books borrowed successfully!";
        }
        catch
        {
            transaction.Rollback();
            TempData["Error"] = "Error during borrowing process.";
        }

        return RedirectToAction("Index");
    }

    public IActionResult ReturnBook(Guid borrowItemId)
    {
        var item = _context.BorrowItems
            .Include(bi => bi.Book)
            .FirstOrDefault(bi => bi.Id == borrowItemId);

        if (item == null || item.Status != BorrowStatus.Borrowed)
        {
            TempData["Error"] = "Cannot return this book.";
            return RedirectToAction("Index");
        }

        item.Status = BorrowStatus.Returned;
        item.Book.Stock += item.Quantity;
        _context.SaveChanges();

        TempData["Success"] = $"{item.Book.Title} has been returned.";
        return RedirectToAction("Index");
    }
    [HttpPost]
    public IActionResult UpdateBorrowStatus(Guid borrowItemId, BorrowStatus status)
    {
        var item = _context.BorrowItems
            .Include(bi => bi.Book)
            .FirstOrDefault(bi => bi.Id == borrowItemId);

        if (item == null)
        {
            TempData["Error"] = "Borrow item not found.";
            return RedirectToAction("Admin");
        }

        item.Status = status;

        if (status == BorrowStatus.Returned)
        {
            item.Book.Stock += item.Quantity;
        }

        _context.SaveChanges();

        TempData["Success"] = $"Status for {item.Book.Title} updated to {status}.";
        return RedirectToAction("Admin");
    }

}
