using Biblioteka.Data;
using Biblioteka.Models;
using Biblioteka.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.AspNetCore.Identity;

namespace Biblioteka.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly PasswordHasher<User> _passwordHasher;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        public IActionResult Index()
        {
            var latestBooks = _context.Books
                .Include(b => b.Author)
                .OrderByDescending(b => b.CreatedAt)
                .Take(3)
                .ToList();

            var news = _context.News
                .OrderByDescending(n => n.CreatedAt)
                .Take(5)
                .ToList();

            ViewBag.News = news;
            return View(latestBooks);
        }

        public IActionResult Shop(string query, bool fromHistory = false)
        {
            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                books = ApplyAdvancedSearch(books, query);

                if (!fromHistory)
                {
                    var userIdString = HttpContext.Session.GetString("UserId");
                    if (userIdString != null)
                    {
                        _context.SearchHistories.Add(new SearchHistory
                        {
                            Id = Guid.NewGuid(),
                            UserId = Guid.Parse(userIdString),
                            Query = query,
                            CreatedAt = DateTime.Now
                        });
                        _context.SaveChanges();
                    }
                }
            }

            return View(books.ToList());
        }

        private IQueryable<Book> ApplyAdvancedSearch(IQueryable<Book> books, string query)
        {
            var tokens = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            IQueryable<Book> result = books;
            string lastOperator = "AND";

            foreach (var token in tokens)
            {
                var upper = token.ToUpper();

                if (upper == "AND" || upper == "OR" || upper == "NOT")
                {
                    lastOperator = upper;
                    continue;
                }

                var term = token.ToLower();

                if (lastOperator == "AND")
                {
                    result = result.Where(b =>
                        b.Title.ToLower().Contains(term) ||
                        b.Author.FullName.ToLower().Contains(term) ||
                        b.Publisher.Name.ToLower().Contains(term) ||
                        b.Genre.Name.ToLower().Contains(term)
                    );
                }
                else if (lastOperator == "OR")
                {
                    result = result.Concat(books.Where(b =>
                        b.Title.ToLower().Contains(term) ||
                        b.Author.FullName.ToLower().Contains(term) ||
                        b.Publisher.Name.ToLower().Contains(term) ||
                        b.Genre.Name.ToLower().Contains(term)
                    )).Distinct();
                }
                else if (lastOperator == "NOT")
                {
                    result = result.Where(b =>
                        !b.Title.ToLower().Contains(term) &&
                        !b.Author.FullName.ToLower().Contains(term) &&
                        !b.Publisher.Name.ToLower().Contains(term) &&
                        !b.Genre.Name.ToLower().Contains(term)
                    );
                }
            }

            return result;
        }



        [HttpGet]
        public IActionResult Login()
        {
            TempData.Remove("Error");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            
            if (user == null)
            {
                TempData["Error"] = "Nieprawid³owy login lub has³o.";
                return View();
            }

            if (!user.IsApproved)
            {
                TempData["Error"] = "Account is not approved by admin yet.";
                return View();
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                TempData["Error"] = "Nieprawid³owy login lub has³o.";
                return View();
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _context.Users
                .AnyAsync(u => u.Email == model.Email);

            if (existingUser)
            {
                ModelState.AddModelError("Email", "U¿ytkownik o takim adresie e-mail ju¿ istnieje.");
                return View(model);
            }
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = model.Name,
                Lastname = model.Lastname,
                Email = model.Email,
                Role = UserRole.User,
                IsApproved = false
            };

            var cart = new Cart
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                User = user
            };
            user.Cart = cart;

            user.Password = _passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Rejestracja przebieg³a pomyœlnie.";
            return RedirectToAction("Login");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
