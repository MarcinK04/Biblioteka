using Biblioteka.Data;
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

                item.Book.Stock -= item.Quantity; // update inventory

                var borrowItem = new BorrowItem
                {
                    BorrowId = borrow.Id,
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    Status = BorrowStatus.Pending
                };
                _context.BorrowItems.Add(borrowItem);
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

        return RedirectToAction("Index", "Home");
    }
}