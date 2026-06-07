using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BookCategoriesController : Controller
    {
        private readonly AppDbContext _context;
        public BookCategoriesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var categories = await _context.BookCategories.ToListAsync();
            return View(categories);
        }

        public async Task<IActionResult> Details(int id)
        {
            var category = await _context.BookCategories
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCategory model)
        {
            // ModelState yoxlamasını müvəqqəti sil
            _context.BookCategories.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Kateqoriya uğurla əlavə edildi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.BookCategories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookCategory model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                _context.BookCategories.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kateqoriya uğurla yeniləndi!";
            }
            catch
            {
                TempData["Error"] = "Xəta baş verdi!";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.BookCategories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.BookCategories.FindAsync(id);
            if (category != null)
            {
                _context.BookCategories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kateqoriya silindi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
