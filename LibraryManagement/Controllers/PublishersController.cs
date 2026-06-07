using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class PublishersController : Controller
    {
        private readonly AppDbContext _context;
        public PublishersController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var publishers = await _context.Publishers
                .Include(p => p.Books)  // kitab sayını göstərmək üçün
                .ToListAsync();
            return View(publishers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var publisher = await _context.Publishers
                .Include(p => p.Books)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Publisher model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Publishers.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Naşir uğurla əlavə edildi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Publisher model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                _context.Publishers.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Naşir uğurla yeniləndi!";
            }
            catch { TempData["Error"] = "Xəta baş verdi!"; }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher != null)
            {
                _context.Publishers.Remove(publisher);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Naşir silindi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
