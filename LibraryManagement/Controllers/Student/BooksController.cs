using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers.Student;

[Authorize(Roles = "Student")]
[Route("Student/[controller]/[action]/{id?}")]
public class BooksController : Controller
{
    private readonly IBookServices _bookService;
    private const int PageSize = 9;

    public BooksController(IBookServices bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        if (page < 1) page = 1;

        var books = await _bookService.GetAllAsync(page, PageSize, search);

        return View("~/Views/Student/Books/Index.cshtml", books);
    }
}