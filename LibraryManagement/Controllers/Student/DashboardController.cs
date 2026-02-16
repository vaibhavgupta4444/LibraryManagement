using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers.Student;

[Authorize(Roles = "Student")]
[Route("Student/[controller]/[action]/{id?}")]
public class DashboardController : Controller
{
    private readonly IDashboardServices _dashboardService;

    public DashboardController(IDashboardServices dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(Guid studentId)
    {
        var model = await _dashboardService.GetStudentDashboardAsync(studentId);
        return View("~/Views/Student/Dashboard/Index.cshtml", model);
    }
}