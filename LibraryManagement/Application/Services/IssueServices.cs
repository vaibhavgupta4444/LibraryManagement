using LibraryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Models;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Application.Services;

public class IssueServices : IIssueServices
{
    private readonly AppDbContext _context;
    private readonly IAuditServices _auditService;

    public IssueServices(AppDbContext context, IAuditServices auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<List<Issue>> GetAllAsync(string? filter)
    {
        var query = _context.Issues
            .Include(i => i.Book)
            .Include(i => i.Student)
            .AsQueryable();

        if (string.Equals(filter, "issued", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate == null);
        else if (string.Equals(filter, "returned", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate != null);
        else if (string.Equals(filter, "overdue", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate == null && i.DueDate < DateTime.Now);
        query = query.OrderByDescending(i => i.IssueDate);

        return await query.ToListAsync();
    }

    public async Task IssueBookAsync(Guid bookId, Guid studentId, DateTime dueDate)
    {
        var book = await _context.Books.FindAsync(bookId);

        if (book == null || book.AvailableCopies <= 0)
            throw new Exception("No copies available");

        book.AvailableCopies--;
        _auditService.SetUpdateAuditFields(book);

        var newIssue = new Issue
        {
            BookId = bookId,
            StudentId = studentId,
            DueDate = dueDate
        };
        _auditService.SetCreateAuditFields(newIssue);
        
        _context.Issues.Add(newIssue);
        await _context.SaveChangesAsync();
    }

    public async Task ReturnBookAsync(Guid issueId)
    {
        var issue = await _context.Issues
            .Include(i => i.Book)
            .FirstOrDefaultAsync(i => i.Id == issueId);

        if (issue == null || issue.ReturnDate != null)
            throw new Exception("Invalid return");

        issue.ReturnDate = DateTime.Now;
        issue.Book.AvailableCopies++;
        _auditService.SetUpdateAuditFields(issue);
        _auditService.SetUpdateAuditFields(issue.Book);

        await _context.SaveChangesAsync();
    }

    public async Task<PaginatedList<Issue>> GetIssuesAsync(int pageIndex, int pageSize, string? filter = null)
    {
        var query = _context.Issues
            .Include(i => i.Book)
            .Include(i => i.Student)
            .AsQueryable();

        if (string.Equals(filter, "issued", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate == null);
        else if (string.Equals(filter, "returned", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate != null);
        else if (string.Equals(filter, "overdue", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate == null && i.DueDate < DateTime.Now);

        query = query.OrderByDescending(i => i.IssueDate);

        return await PaginatedList<Issue>.CreateAsync(query, pageIndex, pageSize, filter);
    }

    public async Task<PaginatedList<Issue>> GetStudentIssuesAsync(Guid studentId, int pageIndex, int pageSize, string? filter = null)
    {
        var query = _context.Issues
            .Include(i => i.Book)
            .Include(i => i.Student)
            .Where(i => i.StudentId == studentId)
            .AsQueryable();

        if (string.Equals(filter, "current", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate == null);
        else if (string.Equals(filter, "returned", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate != null);
        else if (string.Equals(filter, "overdue", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.ReturnDate == null && i.DueDate < DateTime.Now);

        query = query.OrderByDescending(i => i.IssueDate);

        return await PaginatedList<Issue>.CreateAsync(query, pageIndex, pageSize, filter);
    }
}