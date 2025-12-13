using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MainApp.Controllers;

/// <summary>
/// Handles user authentication (register, login, logout)
/// MVC Controller: Returns Views (HTML pages), not JSON
/// </summary>
public class AuthController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    // GET: /Auth/Register
    // Shows the registration form
    [HttpGet]
    public IActionResult Register()
    {
        return View();  // Returns Views/Auth/Register.cshtml
    }

    // POST: /Auth/Register
    // Processes the registration form submission
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        // Check if form data is valid (e.g., email format, password length)
        if (!ModelState.IsValid)
        {
            return View(model);  // Return form with validation errors
        }

        // Create new user
        var user = new User
        {
            UserName = model.Email,
            Email = model.Email
        };

        // Try to create user in database
        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            _logger.LogInformation("User created a new account with password.");

            // Automatically log in the user after registration
            await _signInManager.SignInAsync(user, isPersistent: false);

            // Redirect to dashboard
            return RedirectToAction("Index", "Dashboard");
        }

        // If creation failed, show errors
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    // GET: /Auth/Login
    // Shows the login form
    [HttpGet]
    public IActionResult Login()
    {
        return View();  // Returns Views/Auth/Login.cshtml
    }

    // POST: /Auth/Login
    // Processes the login form submission
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Try to sign in the user
        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            _logger.LogInformation("User logged in.");
            return RedirectToAction("Index", "Dashboard");
        }

        // Login failed
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View(model);
    }

    // POST: /Auth/Logout
    // Logs out the user
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");
        return RedirectToAction("Index", "Home");
    }
}