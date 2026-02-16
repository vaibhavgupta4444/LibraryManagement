using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/[controller]/[action]/{id?}")]
public class IssuesController : Controller
{
    private readonly IIssueServices _issueService;
    private readonly IBookServices _bookService;
    private readonly IStudentServices _studentService;
    private const int PageSize = 10;

    public IssuesController(IIssueServices issueService, IBookServices bookService, IStudentServices studentService)
    {
        _issueService = issueService;
        _bookService = bookService;
        _studentService = studentService;
    }

    public async Task<IActionResult> Index(string? filter, int page = 1)
    {
        if (page < 1) page = 1;

        var issues = await _issueService.GetIssuesAsync(page, PageSize, filter);

        return View("~/Views/Admin/Issues/Index.cshtml", issues);
    }

    [HttpPost]
    public async Task<IActionResult> IssueBook(Guid bookId, Guid studentId, DateTime dueDate)
    {
        try
        {
            await _issueService.IssueBookAsync(bookId, studentId, dueDate);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> ReturnBook(Guid id)
    {
        await _issueService.ReturnBookAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Create()
    {
        return View("~/Views/Admin/Issues/Create.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> SearchStudents(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Json(new List<object>());
            }

            var students = await _studentService.SearchStudentsByEmailAsync(email.Trim());
            var result = students.Select(s => new { 
                id = s.Id, 
                name = s.Name, 
                email = s.Email 
            }).ToList();

            return Json(result);
        }
        catch (Exception ex)
        {
            // Log the error if you have logging setup  
            return Json(new { error = "Search failed. Please try again." });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SearchBooks(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Json(new List<object>());
            }

            var books = await _bookService.SearchBooksAsync(searchTerm.Trim());
            var result = books.Where(b => b.AvailableCopies > 0)
                             .Select(b => new { 
                                 id = b.Id, 
                                 title = b.Title, 
                                 author = b.Author, 
                                 availableCopies = b.AvailableCopies 
                             }).ToList();

            return Json(result);
        }
        catch (Exception ex)
        {
            // Log the error if you have logging setup
            return Json(new { error = "Search failed. Please try again." });
        }
    }
}