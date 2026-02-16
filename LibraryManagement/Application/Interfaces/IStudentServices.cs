using LibraryManagement.Models;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Application.Interfaces;

public interface IStudentServices
{
    Task<PaginatedList<User>> GetAllStudentsAsync(int pageIndex, int pageSize, string? searchTerm = null);
    Task<User?> GetByIdAsync(Guid id);
    Task CreateAsync(User student);
    Task UpdateAsync(User student);
    Task DeleteAsync(Guid id);
    Task<List<User>> SearchStudentsByEmailAsync(string email);
    
}