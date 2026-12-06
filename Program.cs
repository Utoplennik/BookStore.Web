using BookStore.Web.Data;
using BookStore.Web.Filters;
using BookStore.Web.Gravity.Data;
using BookStore.Web.Middleware;
using BookStore.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o => o.Filters.Add<GlobalExceptionFilter>());
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddDbContext<GravityContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Gravity")));
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<PublisherReportRepository>();
builder.Services.AddSingleton<RequestStats>();
builder.Services.AddScoped<LogActionFilter>();

var app = builder.Build();

app.UseMiddleware<RequestTimingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "books-by-year",
    pattern: "books/year/{year:int:min(1450)}",
    defaults: new { controller = "Book", action = "ByYear" });

app.MapControllerRoute(
    name: "books-by-isbn",
    pattern: "books/isbn/{isbn:regex(^\\d{{13}}$)}",
    defaults: new { controller = "Book", action = "ByIsbn" });

app.MapControllerRoute(
    name: "docs",
    pattern: "docs/{*path}",
    defaults: new { controller = "Home", action = "Docs" });

app.MapAreaControllerRoute(
    name: "gravity-area",
    areaName: "Gravity",
    pattern: "Gravity/{controller=Books}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "admin-area",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
