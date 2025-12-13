using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MainApp.Controllers;

/// <summary>
/// Dashboard - Protected area, requires login
/// </summary>
[Authorize]  // This attribute ensures only logged-in users can access
public class DashboardController : Controller
{
    // GET: /Dashboard
    public IActionResult Index()
    {
        // User.Identity.Name contains the logged-in user's email
        ViewData["UserEmail"] = User.Identity?.Name;
        return View();
    }
}
