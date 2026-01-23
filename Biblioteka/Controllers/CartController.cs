using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    private Guid GetUserId()
    {
        return Guid.Parse(HttpContext.Session.GetString("UserId"));
    }
    public IActionResult Index()
    {
        var userId = GetUserId();

        var cart = _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Book)
            .FirstOrDefault(c => c.UserId == userId);

        return View(cart);
    }
    [HttpPost]
    public IActionResult AddToCart(Guid bookId, int quantity)
    {
        if (quantity <= 0) quantity = 1;

        var userId = GetUserId();
        var cart = _context.Carts.First(c => c.UserId == userId);

        var book = _context.Books.Find(bookId);
        if (book == null || book.Stock <= 0)
        {
            TempData["Error"] = "Book is out of stock.";
            return RedirectToAction("Shop", "Home");
        }

        var item = _context.CartItems
            .FirstOrDefault(ci => ci.CartId == cart.Id && ci.BookId == bookId);

        if (item == null)
        {
            item = new CartItem
            {
                CartId = cart.Id,
                BookId = bookId,
                Quantity = Math.Min(quantity, book.Stock)
            };
            _context.CartItems.Add(item);
        }
        else
        {
            int newQuantity = item.Quantity + quantity;
            if (newQuantity > book.Stock)
            {
                TempData["Error"] = $"Cannot add more than {book.Stock} copies of {book.Title}.";
                item.Quantity = book.Stock;
            }
            else
            {
                item.Quantity = newQuantity;
            }
        }

        _context.SaveChanges();
        return RedirectToAction("Shop", "Home");
    }

    [HttpPost]
    public IActionResult RemoveQuantity(Guid id, int quantity)
    {
        var item = _context.CartItems.Find(id);
        if (item == null)
            return RedirectToAction("Index");

        if (quantity >= item.Quantity)
        {
            _context.CartItems.Remove(item);
        }
        else
        {
            item.Quantity -= quantity;
        }

        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Remove(Guid id)
    {
        var item = _context.CartItems.Find(id);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    public IActionResult AddOne(Guid id)
    {
        var item = _context.CartItems
            .Include(ci => ci.Book)
            .First(ci => ci.Id == id);

        if (item.Quantity >= item.Book.Stock)
        {
            TempData["Error"] = "No more copies available.";
            return RedirectToAction("Index");
        }

        item.Quantity++;
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

}
