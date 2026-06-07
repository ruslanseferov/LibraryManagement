using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class AuthorContactsController : Controller
    {
        private readonly AppDbContext _context;
        public AuthorContactsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var contacts = await _context.AuthorContacts
                .Include(ac => ac.Author)
                .ToListAsync();
            return View(contacts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contact = await _context.AuthorContacts
                .Include(ac => ac.Author)
                .FirstOrDefaultAsync(ac => ac.Id == id);
            if (contact == null) return NotFound();
            return View(contact);
        }

        public IActionResult Create(int? authorId)
        {
            var authors = _context.Authors
                .Select(a => new { a.Id, FullName = a.FirstName + " " + a.LastName })
                .ToList();
            ViewBag.AuthorId = new SelectList(authors, "Id", "FullName", authorId);

            var model = new AuthorContact();
            if (authorId.HasValue) model.AuthorId = authorId.Value;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorContact model)
        {
            ModelState.Remove("Author");

            if (!ModelState.IsValid)
            {
                var authors = _context.Authors
                    .Select(a => new { a.Id, FullName = a.FirstName + " " + a.LastName })
                    .ToList();
                ViewBag.AuthorId = new SelectList(authors, "Id", "FullName", model.AuthorId);
                return View(model);
            }

            _context.AuthorContacts.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Əlaqə məlumatı uğurla əlavə edildi!";
            return RedirectToAction("Details", "Authors", new { id = model.AuthorId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contact = await _context.AuthorContacts.FindAsync(id);
            if (contact == null) return NotFound();

            var authors = _context.Authors
                .Select(a => new { a.Id, FullName = a.FirstName + " " + a.LastName })
                .ToList();
            ViewBag.AuthorId = new SelectList(authors, "Id", "FullName", contact.AuthorId);
            return View(contact);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AuthorContact model)
        {
            ModelState.Remove("Author");

            if (!ModelState.IsValid)
            {
                var authors = _context.Authors
                    .Select(a => new { a.Id, FullName = a.FirstName + " " + a.LastName })
                    .ToList();
                ViewBag.AuthorId = new SelectList(authors, "Id", "FullName", model.AuthorId);
                return View(model);
            }

            try
            {
                _context.AuthorContacts.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Əlaqə məlumatı uğurla yeniləndi!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Xəta baş verdi: " + ex.Message;
            }

            return RedirectToAction("Details", "Authors", new { id = model.AuthorId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.AuthorContacts
                .Include(ac => ac.Author)
                .FirstOrDefaultAsync(ac => ac.Id == id);
            if (contact == null) return NotFound();
            return View(contact);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contact = await _context.AuthorContacts.FindAsync(id);
            if (contact == null) return RedirectToAction(nameof(Index));

            int authorId = contact.AuthorId;
            _context.AuthorContacts.Remove(contact);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Əlaqə məlumatı silindi!";

            return RedirectToAction("Details", "Authors", new { id = authorId });
        }
    }
}
