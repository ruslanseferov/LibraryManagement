using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly AppDbContext _context;
        public BooksController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Books
                .Include(b => b.BookCategory)
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.BookCategory)
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        private void PopulateDropdowns(Book? book = null)
        {
            ViewBag.BookCategoryId = new SelectList(_context.BookCategories, "Id", "Name", book?.BookCategoryId);
            ViewBag.PublisherId = new SelectList(_context.Publishers, "Id", "Name", book?.PublisherId);
            ViewBag.Authors = _context.Authors
                .Select(a => new { a.Id, FullName = a.FirstName + " " + a.LastName })
                .ToList();
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book model, int[] selectedAuthors)
        {
            if (!ModelState.IsValid) { PopulateDropdowns(model); return View(model); }

            _context.Books.Add(model);
            await _context.SaveChangesAsync();

            foreach (var authorId in selectedAuthors)
                _context.BookAuthors.Add(new BookAuthor { BookId = model.Id, AuthorId = authorId });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Kitab uğurla əlavə edildi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            PopulateDropdowns(book);
            ViewBag.SelectedAuthors = book.BookAuthors.Select(ba => ba.AuthorId).ToList();
            return View(book);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Book model, int[] selectedAuthors)
        {
            if (!ModelState.IsValid) { PopulateDropdowns(model); return View(model); }
            try
            {
                _context.Books.Update(model);

                var existing = _context.BookAuthors.Where(ba => ba.BookId == model.Id);
                _context.BookAuthors.RemoveRange(existing);

                foreach (var authorId in selectedAuthors)
                    _context.BookAuthors.Add(new BookAuthor { BookId = model.Id, AuthorId = authorId });

                await _context.SaveChangesAsync();
                TempData["Success"] = "Kitab uğurla yeniləndi!";
            }
            catch { TempData["Error"] = "Xəta baş verdi!"; }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books
                .Include(b => b.BookCategory)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kitab silindi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
