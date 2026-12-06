using System.Diagnostics;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace BookStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly IActionDescriptorCollectionProvider _actions;

    public HomeController(IActionDescriptorCollectionProvider actions)
    {
        _actions = actions;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Docs(string? path)
    {
        ViewBag.Path = path;
        return View();
    }

    public IActionResult Routes()
    {
        var list = _actions.ActionDescriptors.Items
            .OfType<ControllerActionDescriptor>()
            .Select(d =>
            {
                var area = d.RouteValues.TryGetValue("area", out var a) && !string.IsNullOrEmpty(a) ? $"/{a}" : "";
                var route = d.AttributeRouteInfo?.Template is string tpl
                    ? "/" + tpl.TrimStart('/')
                    : $"{area}/{d.ControllerName}/{d.ActionName}";
                var methods = d.ActionConstraints?
                    .OfType<HttpMethodActionConstraint>()
                    .SelectMany(c => c.HttpMethods)
                    .Distinct()
                    .ToList();
                var methodText = methods is { Count: > 0 } ? string.Join(", ", methods) : "GET";
                return new RouteInfo(route, $"{d.ControllerName}.{d.ActionName}", methodText);
            })
            .OrderBy(r => r.Route)
            .ToList();

        return View(list);
    }

    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        return View(new ErrorViewModel
        {
            Code = code,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
