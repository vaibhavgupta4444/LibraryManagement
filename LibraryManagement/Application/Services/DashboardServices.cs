using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Infrastructure.Data;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Application.Services
{
    public class DashboardServices : IDashboardServices
    {
        private readonly AppDbContext _context;

        public DashboardServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LibrarianDashboardViewModel> GetLibrarianDashboardAsync()
        {
            var totalBooks = await _context.Books.CountAsync();
            var totalStudents = await _context.Users.Where(u => u.Role == Role.Student).CountAsync();

            var issuedBooksCount = await _context.Issues
                .CountAsync(i => i.ReturnDate == null);

            var overdueBooksCount = await _context.Issues
                .CountAsync(i => i.ReturnDate == null && i.DueDate < DateTime.UtcNow);

            return new LibrarianDashboardViewModel
            {
                TotalBooks = totalBooks,
                TotalStudents = totalStudents,
                IssuedBooksCount = issuedBooksCount,
                OverdueBooksCount = overdueBooksCount
            };
        }

        public async Task<StudentDashboardViewModel> GetStudentDashboardAsync(Guid studentId)
        {
            var issuedBooks = await _context.Issues
                .Include(i => i.Book)
                .Where(i => i.StudentId == studentId && i.ReturnDate == null)
                .ToListAsync();

            var overdueBooks = issuedBooks
                .Where(i => i.DueDate < DateTime.UtcNow)
                .ToList();

            return new StudentDashboardViewModel
            {
                IssuedBooks = issuedBooks,
                OverdueBooks = overdueBooks
            };
        }
    }
}