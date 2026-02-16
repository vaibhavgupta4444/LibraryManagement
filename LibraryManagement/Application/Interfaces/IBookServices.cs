using LibraryManagement.Models;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Application.Interfaces;

public interface IBookServices
{
    Task<PaginatedList<Book>> GetAllAsync(int pageIndex, int pageSize, string? searchTerm = null);
    Task<Book?> GetByIdAsync(Guid id);
    Task CreateAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Guid id);
    Task<List<Book>> SearchBooksAsync(string searchTerm);

}