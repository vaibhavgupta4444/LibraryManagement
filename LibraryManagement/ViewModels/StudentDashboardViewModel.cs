using LibraryManagement.Models;

namespace LibraryManagement.ViewModels;

public class StudentDashboardViewModel
{
    public List<Issue> IssuedBooks { get; set; } = new();
    public List<Issue> OverdueBooks { get; set; } = new();
}