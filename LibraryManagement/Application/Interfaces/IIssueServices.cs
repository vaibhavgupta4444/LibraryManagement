using LibraryManagement.Models;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Application.Interfaces;

public interface IIssueServices
{
    Task<List<Issue>> GetAllAsync(string? filter);
    Task IssueBookAsync(Guid bookId, Guid studentId, DateTime dueDate);
    Task ReturnBookAsync(Guid issueId);
    Task<PaginatedList<Issue>> GetIssuesAsync(int pageIndex, int pageSize, string? filter = null);
    Task<PaginatedList<Issue>> GetStudentIssuesAsync(Guid studentId, int pageIndex, int pageSize, string? filter = null);
}