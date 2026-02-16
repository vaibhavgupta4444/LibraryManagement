namespace LibraryManagement.ViewModels;

public class LibrarianDashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalStudents { get; set; }
    public int IssuedBooksCount { get; set; }
    public int OverdueBooksCount { get; set; }
}