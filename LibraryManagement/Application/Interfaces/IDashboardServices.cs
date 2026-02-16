using LibraryManagement.ViewModels;

namespace LibraryManagement.Application.Interfaces;

public interface IDashboardServices
{
    Task<LibrarianDashboardViewModel> GetLibrarianDashboardAsync();
    Task<StudentDashboardViewModel> GetStudentDashboardAsync(Guid studentId);
}