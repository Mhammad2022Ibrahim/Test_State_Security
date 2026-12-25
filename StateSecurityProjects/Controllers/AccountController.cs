using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using StateSecurityProjects.Data;
using StateSecurityProjects.Models;

namespace StateSecurityProjects.Controllers;

public class AccountController : Controller
{
    private readonly DawemContext _context;

    public AccountController(DawemContext context) => _context = context;

    public IActionResult Register()
    {
        var authorizationResult = RequireAdminForRegistration();
        return authorizationResult ?? View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var authorizationResult = RequireAdminForRegistration();
        if (authorizationResult != null) return authorizationResult;
        model.Username = model.Username.Trim();
        if (!ModelState.IsValid) return View(model);

        if (await _context.Users.AnyAsync(u => u.Username == model.Username))
        {
            ModelState.AddModelError("Username", "Username already exists.");
            return View(model);
        }

        var user = new User
        {
            Username = model.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Role = "user"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        TempData["RegistrationSuccess"] = $"Account for {user.Username} created.";
        return RedirectToAction(nameof(Register));
    }

    public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.Username = model.Username.Trim();
        if (!ModelState.IsValid) return View(model);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        HttpContext.Session.Clear();
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("Role", user.Role);
        return RedirectToAction("Index", "Home");
    }

    private IActionResult? RequireAdminForRegistration()
    {
        if (HttpContext.Session.GetString("Role") == "admin") return null;
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            return RedirectToAction(nameof(Login));
        return Forbid();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
