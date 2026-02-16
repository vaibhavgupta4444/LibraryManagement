using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/[controller]/[action]/{id?}")]
public class BooksController : Controller
{
    private readonly IBookServices _bookService;
    private const int PageSize = 10;

    public BooksController(IBookServices bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        if (page < 1) page = 1;

        var books = await _bookService.GetAllAsync(page, PageSize, search);

        return View("~/Views/Admin/Books/Index.cshtml", books);
    }

    public IActionResult Create()
    {
        return View("~/Views/Admin/Books/Create.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        await _bookService.CreateAsync(book);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);
        return View("~/Views/Admin/Books/Edit.cshtml", book);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        await _bookService.UpdateAsync(book);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        await _bookService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);
        return View("~/Views/Admin/Books/Details.cshtml", book);
    }
}