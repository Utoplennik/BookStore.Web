using System.Text;
using BookStore.Web.Filters;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
public class BookController : Controller
{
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

    public IActionResult Index()
    {
        return View(BookStoreMemory.Books);
    }

    [HttpGet("Book/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        return book is null ? NotFound() : View(book);
    }

    public IActionResult ByYear(int year)
    {
        var books = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();
        ViewData["Title"] = $"Książki z roku {year}";
        return View("Index", books);
    }

    public IActionResult ByIsbn(string isbn)
    {
        var normalized = isbn.Replace("-", "").Replace(" ", "");
        var book = BookStoreMemory.Books
            .FirstOrDefault(b => b.Isbn.Replace("-", "").Replace(" ", "") == normalized);
        return book is null ? NotFound() : RedirectToAction(nameof(Details), new { id = book.Id });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new BookFormViewModel());
    }

    [HttpPost]
    public IActionResult Create(BookFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        BookStoreMemory.Books.Add(new Book
        {
            Id = BookStoreMemory.Books.Count > 0 ? BookStoreMemory.Books.Max(b => b.Id) + 1 : 1,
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
}
