using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly AppDbContext _context;
        public AuthorsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var authors = await _context.Authors
                .Include(a => a.AuthorContact)
                .Include(a => a.BookAuthors)
                .ToListAsync();
            return View(authors);
        }

        public async Task<IActionResult> Details(int id)
        {
            var author = await _context.Authors
                .Include(a => a.AuthorContact)
                .Include(a => a.BookAuthors).ThenInclude(ba => ba.Book)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (author == null) return NotFound();
            return View(author);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Authors.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Müəllif uğurla əlavə edildi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var author = await _context.Authors
                .Include(a => a.AuthorContact)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (author == null) return NotFound();
            return View(author);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Author model)
        {
            if (id != model.Id) return NotFound();

            // Navigation property-ləri ModelState-dən çıxart
            ModelState.Remove("AuthorContact");
            ModelState.Remove("BookAuthors");

            if (!ModelState.IsValid) return View(model);

            try
            {
                _context.Authors.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Müəllif uğurla yeniləndi!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Xəta baş verdi: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var author = await _context.Authors
                .Include(a => a.AuthorContact)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (author == null) return NotFound();
            return View(author);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Müəllif silindi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
