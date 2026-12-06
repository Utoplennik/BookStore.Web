using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AuthorsController : Controller
{
    private static readonly List<string> Authors = new()
    {
        "Stanisław Lem",
        "Bolesław Prus",
        "Henryk Sienkiewicz"
    };

    public IActionResult Index()
    {
        return View(Authors);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("name", "Nazwa autora jest wymagana");
            return View();
        }

        Authors.Add(name.Trim());
        TempData["Success"] = $"Dodano autora „{name.Trim()}”.";
        return RedirectToAction(nameof(Index));
    }
}
