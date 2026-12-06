using BookStore.Web.Gravity.Data;
using BookStore.Web.Gravity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Areas.Gravity.Controllers;

[Area("Gravity")]
public class BooksController : Controller
{
    private readonly GravityContext _context;

    public BooksController(GravityContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var books = _context.Books
            .Include(b => b.Language)
            .Include(b => b.Publisher);
        return View(await books.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .FirstOrDefaultAsync(m => m.BookId == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    public IActionResult Create()
    {
        ViewData["LanguageId"] = new SelectList(_context.BookLanguages, "LanguageId", "LanguageId");
        ViewData["PublisherId"] = new SelectList(_context.Publishers, "PublisherId", "PublisherId");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("BookId,Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")] Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["LanguageId"] = new SelectList(_context.BookLanguages, "LanguageId", "LanguageId", book.LanguageId);
        ViewData["PublisherId"] = new SelectList(_context.Publishers, "PublisherId", "PublisherId", book.PublisherId);
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        ViewData["LanguageId"] = new SelectList(_context.BookLanguages, "LanguageId", "LanguageId", book.LanguageId);
        ViewData["PublisherId"] = new SelectList(_context.Publishers, "PublisherId", "PublisherId", book.PublisherId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")] Book book)
    {
        if (id != book.BookId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Books.AnyAsync(e => e.BookId == book.BookId))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["LanguageId"] = new SelectList(_context.BookLanguages, "LanguageId", "LanguageId", book.LanguageId);
        ViewData["PublisherId"] = new SelectList(_context.Publishers, "PublisherId", "PublisherId", book.PublisherId);
        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .FirstOrDefaultAsync(m => m.BookId == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is not null)
        {
            _context.Books.Remove(book);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
