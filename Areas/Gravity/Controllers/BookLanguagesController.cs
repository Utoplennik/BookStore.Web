using BookStore.Web.Gravity.Data;
using BookStore.Web.Gravity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Areas.Gravity.Controllers;

[Area("Gravity")]
public class BookLanguagesController : Controller
{
    private readonly GravityContext _context;

    public BookLanguagesController(GravityContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.BookLanguages.AsNoTracking().OrderBy(l => l.LanguageName).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var language = await _context.BookLanguages.AsNoTracking().FirstOrDefaultAsync(m => m.LanguageId == id);
        if (language is null)
        {
            return NotFound();
        }

        return View(language);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LanguageCode,LanguageName")] BookLanguage bookLanguage)
    {
        if (ModelState.IsValid)
        {
            _context.Add(bookLanguage);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(bookLanguage);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var bookLanguage = await _context.BookLanguages.FindAsync(id);
        if (bookLanguage is null)
        {
            return NotFound();
        }
        return View(bookLanguage);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("LanguageId,LanguageCode,LanguageName")] BookLanguage bookLanguage)
    {
        if (id != bookLanguage.LanguageId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(bookLanguage);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.BookLanguages.AnyAsync(e => e.LanguageId == bookLanguage.LanguageId))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(bookLanguage);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var bookLanguage = await _context.BookLanguages.AsNoTracking().FirstOrDefaultAsync(m => m.LanguageId == id);
        if (bookLanguage is null)
        {
            return NotFound();
        }

        return View(bookLanguage);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var bookLanguage = await _context.BookLanguages.FindAsync(id);
        if (bookLanguage is null)
        {
            return NotFound();
        }

        _context.BookLanguages.Remove(bookLanguage);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Nie można usunąć języka „{bookLanguage.LanguageName}” – jest przypisany do książek.";
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = $"Usunięto język „{bookLanguage.LanguageName}”.";
        return RedirectToAction(nameof(Index));
    }
}
