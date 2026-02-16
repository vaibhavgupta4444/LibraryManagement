using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers.Student;

[Authorize(Roles = "Student")]
[Route("Student/[controller]/[action]/{id?}")]
public class MyBooksController : Controller
{
    private readonly IIssueServices _issueService;

    public MyBooksController(IIssueServices issueService)
    {
        _issueService = issueService;
    }

    public async Task<IActionResult> Index(Guid studentId, int pageIndex = 1, string filter = "all", int pageSize = 10)
    {
        if (studentId == Guid.Empty)
        {
            var studentIdStr = HttpContext.Session.GetString("UserId");
            if (Guid.TryParse(studentIdStr, out var sessionStudentId))
                studentId = sessionStudentId;
        }

        var issues = await _issueService.GetStudentIssuesAsync(studentId, pageIndex, pageSize, filter);
        
        ViewBag.StudentId = studentId;
        ViewBag.CurrentFilter = filter;
        
        return View("~/Views/Student/MyBooks/Index.cshtml", issues);
    }
}