using LibraryManagement.Data;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context) => _context = context;

    public IActionResult Index()
    {
        ViewBag.BookCount = _context.Books.Count();
        ViewBag.AuthorCount = _context.Authors.Count();
        ViewBag.CategoryCount = _context.BookCategories.Count();
        ViewBag.PublisherCount = _context.Publishers.Count();
        return View();
    }
}
