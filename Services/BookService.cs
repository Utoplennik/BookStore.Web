using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<Book>> GetPageAsync(int page, int pageSize, string? search = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<Book> q = _db.Books.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(b => b.Title.Contains(search));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(b => b.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Book>(items, page, pageSize, total);
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        return _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    }

    public Task<List<Book>> GetByYearAsync(int year)
    {
        return _db.Books.AsNoTracking()
            .Where(b => b.PublicationDate.HasValue && b.PublicationDate.Value.Year == year)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public Task<Book?> GetByIsbnAsync(string isbn)
    {
        var normalized = isbn.Replace("-", "").Replace(" ", "");
        return _db.Books.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Isbn.Replace("-", "").Replace(" ", "") == normalized);
    }

    public Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
    {
        return _db.Books.AsNoTracking()
            .AnyAsync(b => b.Isbn == isbn && (!excludeId.HasValue || b.Id != excludeId.Value));
    }

    public async Task<Book> AddAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var existing = await _db.Books.FindAsync(book.Id);
        if (existing is null)
        {
            return false;
        }

        existing.Title = book.Title;
        existing.Isbn = book.Isbn;
        existing.PublicationDate = book.PublicationDate;
        existing.NumPages = book.NumPages;
        existing.Price = book.Price;
        existing.Author = book.Author;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Books.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _db.Books.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
