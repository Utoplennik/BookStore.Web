using System.Text;
using BookStore.Web.Filters;
using BookStore.Web.Models;
using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
public class BookController : Controller
{
    private readonly IBookService _books;

    public BookController(IBookService books)
    {
        _books = books;
    }

    public IActionResult Hello()
    {
        return Content("Witaj w BookStore!", "text/plain; charset=utf-8");
    }

    public IActionResult Status(int code = 200)
    {
        return StatusCode(code);
    }

    public IActionResult Boom()
    {
        throw new InvalidOperationException("Celowy wyjątek");
    }

    public IActionResult Echo([FromQuery] string name = "nieznajomy", [FromQuery] int count = 1)
    {
        return Content(string.Join("\n", Enumerable.Repeat($"Cześć, {name}!", Math.Clamp(count, 1, 20))));
    }

    public IActionResult Square(int id)
    {
        return Content($"{id}^2 = {id * id}");
    }

    [HttpPost]
    public IActionResult Import([FromBody] BookDto dto)
    {
        return Json(new { received = dto.Title, dto.Isbn, dto.Price });
    }

    public IActionResult Inspect()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Method: {Request.Method}");
        sb.AppendLine($"Path: {Request.Path}{Request.QueryString}");
        foreach (var h in Request.Headers)
        {
            sb.AppendLine($"{h.Key}: {h.Value}");
        }
        return Content(sb.ToString(), "text/plain; charset=utf-8");
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 5, string? search = null)
    {
        ViewBag.Search = search;
        var result = await _books.GetPageAsync(page, pageSize, search);
        return View(result);
    }

    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
        return book is null ? NotFound() : View(book);
    }

    public async Task<IActionResult> ByYear(int year)
    {
        var books = await _books.GetByYearAsync(year);
        ViewData["Title"] = $"Książki z roku {year}";
        return View("Index", new PagedResult<Book>(books, 1, Math.Max(1, books.Count), books.Count));
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = await _books.GetByIsbnAsync(isbn);
        return book is null ? NotFound() : RedirectToAction(nameof(Details), new { id = book.Id });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new BookFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (await _books.IsbnExistsAsync(vm.Isbn))
        {
            ModelState.AddModelError(nameof(vm.Isbn), "Książka z takim numerem ISBN już istnieje");
        }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        await _books.AddAsync(new Book
        {
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        var vm = new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate,
            NumPages = book.NumPages,
            Price = book.Price,
            Author = book.Author
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
    {
        if (id != vm.Id)
        {
            return BadRequest();
        }

        if (await _books.IsbnExistsAsync(vm.Isbn, id))
        {
            ModelState.AddModelError(nameof(vm.Isbn), "Książka z takim numerem ISBN już istnieje");
        }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var updated = await _books.UpdateAsync(new Book
        {
            Id = vm.Id,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = $"Zaktualizowano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        return book is null ? NotFound() : View(book);
    }

    [HttpPost]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _books.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        TempData["Success"] = "Usunięto książkę.";
        return RedirectToAction(nameof(Index));
    }
}
