using LibraryManagement.Infrastructure.Data;
using LibraryManagement.Models;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Application.Interfaces;
using BCrypt.Net;

namespace LibraryManagement.Application.Services;

public class StudentServices : IStudentServices
{
    private readonly AppDbContext _context;
    private readonly IAuditServices _auditService;

    public StudentServices(AppDbContext context, IAuditServices auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<PaginatedList<User>> GetAllStudentsAsync(int pageIndex, int pageSize, string? searchTerm = null)
    {
        var query = _context.Users.Where(u => u.Role == Role.Student).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(u => u.Name.Contains(searchTerm) || u.Email.Contains(searchTerm));
        }

        query = query.OrderBy(u => u.Name);

        return await PaginatedList<User>.CreateAsync(query, pageIndex, pageSize, searchTerm);
    }

    public async Task<User?> GetByIdAsync(Guid id)
        => await _context.Users.FindAsync(id);

    public async Task CreateAsync(User student)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == student.Email.ToLower());
        
        if (existingUser != null)
        {
            throw new InvalidOperationException($"A user with email '{student.Email}' already exists.");
        }
        
        if (string.IsNullOrEmpty(student.Password))
        {
            student.Password = BCrypt.Net.BCrypt.HashPassword("password123");
        }
        else
        {
            student.Password = BCrypt.Net.BCrypt.HashPassword(student.Password);
        }
        student.Role = Role.Student;
        _auditService.SetCreateAuditFields(student);
        
        _context.Users.Add(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User student)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == student.Email.ToLower() && u.Id != student.Id);
        
        if (existingUser != null)
        {
            throw new InvalidOperationException($"A user with email '{student.Email}' already exists.");
        }

        var existingStudent = await _context.Users.FindAsync(student.Id);
        if (existingStudent == null)
        {
            throw new InvalidOperationException("Student not found.");
        }

        existingStudent.Name = student.Name;
        existingStudent.Email = student.Email;
        existingStudent.Role = student.Role;
        _auditService.SetUpdateAuditFields(existingStudent);

        if (!string.IsNullOrWhiteSpace(student.Password))
        {
            existingStudent.Password = BCrypt.Net.BCrypt.HashPassword(student.Password);
        }
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Failed to update student: {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var student = await _context.Users.FindAsync(id);
        if (student != null)
        {
            _context.Users.Remove(student);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<User>> SearchStudentsByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return new List<User>();

        return await _context.Users
            .Where(u => u.Role == Role.Student && u.Email.Contains(email))
            .OrderBy(u => u.Email)
            .ToListAsync();
    }
}