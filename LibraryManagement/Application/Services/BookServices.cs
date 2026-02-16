using LibraryManagement.Application.Interfaces;
using LibraryManagement.Infrastructure.Data;
using LibraryManagement.Models;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Application.Services;

public class BookServices : IBookServices
{
    private readonly AppDbContext _context;
    private readonly IAuditServices _auditService;

    public BookServices(AppDbContext context, IAuditServices auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<PaginatedList<Book>> GetAllAsync(int pageIndex, int pageSize, string? searchTerm = null)
    {
        var query = _context.Books.AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(b => b.Title.Contains(searchTerm) || b.Author.Contains(searchTerm));
        }

        query = query.OrderBy(b => b.Title);

        return await PaginatedList<Book>.CreateAsync(query, pageIndex, pageSize, searchTerm);
    }
    
    public async Task<Book?> GetByIdAsync(Guid id)
        => await _context.Books.FindAsync(id);

    public async Task CreateAsync(Book book)
    {
        book.AvailableCopies = book.TotalCopies;
        _auditService.SetCreateAuditFields(book);
        
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        var existingBook = await _context.Books.FindAsync(book.Id);
        if (existingBook == null)
        {
            throw new InvalidOperationException("Book not found.");
        }
        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.TotalCopies = book.TotalCopies;
        existingBook.AvailableCopies = book.AvailableCopies;
        _auditService.SetUpdateAuditFields(existingBook);
        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Book>> SearchBooksAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<Book>();

        return await _context.Books
            .Where(b => b.Title.Contains(searchTerm) || b.Author.Contains(searchTerm))
            .OrderBy(b => b.Title)
            .ToListAsync();
    }
}