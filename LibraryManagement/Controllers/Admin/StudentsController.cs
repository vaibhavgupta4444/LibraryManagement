using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/[controller]/[action]/{id?}")]
public class StudentsController : Controller
{
    private readonly IStudentServices _studentService;
    private readonly IIssueServices _issueService;
    private const int PageSize = 10;

    public StudentsController(IStudentServices studentService, IIssueServices issueService)
    {
        _studentService = studentService;
        _issueService = issueService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        if (page < 1) page = 1;

        var students = await _studentService.GetAllStudentsAsync(page, PageSize, search);

        return View("~/Views/Admin/Students/Index.cshtml", students);
    }

    public IActionResult Create()
    {
        return View("~/Views/Admin/Students/Create.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> Create(User student)
    {
        if (!ModelState.IsValid)
            return View(student);

        try
        {
            await _studentService.CreateAsync(student);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Email", ex.Message);
            return View("~/Views/Admin/Students/Create.cshtml", student);
        }
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = $"Student with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new EditUserViewModel
            {
                Id = student.Id,
                CreatedAt = student.CreatedAt,
                UpdatedAt = student.UpdatedAt,
                CreatedBy = student.CreatedBy,
                UpdatedBy = student.UpdatedBy,
                Name = student.Name,
                Email = student.Email,
                Role = student.Role,
                Password = null
            };

            return View("~/Views/Admin/Students/Edit.cshtml", viewModel);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading student: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Students/Edit.cshtml", model);
        }

        try
        {
            var student = new User
            {
                Id = model.Id,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                CreatedBy = model.CreatedBy,
                UpdatedBy = model.UpdatedBy,
                Name = model.Name,
                Email = model.Email,
                Role = model.Role,
                Password = model.Password ?? string.Empty
            };
            
            await _studentService.UpdateAsync(student);
     
            TempData["SuccessMessage"] = $"Student '{student.Name}' has been updated successfully.";
            
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("~/Views/Admin/Students/Edit.cshtml", model);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An unexpected error occurred: {ex.Message}");
            return View("~/Views/Admin/Students/Edit.cshtml", model);
        }
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        await _studentService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ViewBooks(Guid id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student == null)
        {
            TempData["ErrorMessage"] = "Student not found.";
            return RedirectToAction(nameof(Index));
        }

        var issues = await _issueService.GetAllAsync(null);
        var studentBooks = issues
            .Where(i => i.StudentId == id)
            .OrderByDescending(i => i.IssueDate)
            .ToList();

        ViewData["StudentName"] = student.Name;
        ViewData["StudentEmail"] = student.Email;
        return View("~/Views/Admin/Students/ViewBooks.cshtml", studentBooks);
    }

    [HttpGet]
    public async Task<IActionResult> TestStudent(Guid id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student == null)
        {
            return Json(new { success = false, message = "Student not found", id = id });
        }

        return Json(new { 
            success = true, 
            student = new { 
                id = student.Id, 
                name = student.Name, 
                email = student.Email, 
                role = student.Role.ToString(),
                createdAt = student.CreatedAt,
                updatedAt = student.UpdatedAt
            }
        });
    }
}