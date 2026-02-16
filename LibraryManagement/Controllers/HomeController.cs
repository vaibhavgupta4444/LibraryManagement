using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Auth");
    }
}