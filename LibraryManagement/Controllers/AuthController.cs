using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (IsUserAuthenticated())
        {
            return RedirectBasedOnRole();
        }
        else
        {
            return RedirectToAction("Login");
        }
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (IsUserAuthenticated())
        {
            return RedirectBasedOnRole();
        }
        
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(model);
        
        if (result.Success)
        {
          
            HttpContext.Session.SetString("JWTToken", result.Token);
            HttpContext.Session.SetString("UserRole", result.Role);
            HttpContext.Session.SetString("UserId", result.UserId.ToString());
            HttpContext.Session.SetString("UserName", result.UserName);

            Response.Cookies.Append("AuthToken", result.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            if (result.Role == "Admin")
            {
                return Redirect("/Admin/Dashboard/Index");
            }
            else
            {
                return Redirect($"/Student/Dashboard/Index?studentId={result.UserId}");
            }
        }

        ModelState.AddModelError("", result.Message);
        return View(model);
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete("AuthToken");
        return RedirectToAction("Login");
    }

    private bool IsUserAuthenticated()
    {
        var userRole = HttpContext.Session.GetString("UserRole");
        var userId = HttpContext.Session.GetString("UserId");
        var token = HttpContext.Session.GetString("JWTToken");

        return !string.IsNullOrEmpty(userRole) && 
               !string.IsNullOrEmpty(userId) && 
               !string.IsNullOrEmpty(token);
    }

    private IActionResult RedirectBasedOnRole()
    {
        var role = HttpContext.Session.GetString("UserRole");
        var userId = HttpContext.Session.GetString("UserId");

        if (role == "Admin")
        {
            return Redirect("/Admin/Dashboard/Index");
        }
        else if (role == "Student" && !string.IsNullOrEmpty(userId))
        {
            return Redirect($"/Student/Dashboard/Index?studentId={userId}");
        }

        HttpContext.Session.Clear();
        Response.Cookies.Delete("AuthToken");
        return RedirectToAction("Login");
    }
}