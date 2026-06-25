using Microsoft.AspNetCore.Mvc;
using AirbnbBookingApp.Models;
using AirbnbBookingApp.Data;
using AirbnbBookingApp.Helpers;
using System;
using System.Linq;

namespace AirbnbBookingApp.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (HttpContext.Session.GetString("UserId") != null)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var hashedPassword = PasswordHasher.HashPassword(model.Password);
        
        // Query user from SQLite database
        var user = _context.Users.FirstOrDefault(u =>
            u.Email.ToLower() == model.Email.ToLower() &&
            u.PasswordHash == hashedPassword);

        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password. Please try again.");
            return View(model);
        }

        // Set session
        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserEmail", user.Email);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/Register
    [HttpGet]
    public IActionResult Register()
    {
        if (HttpContext.Session.GetString("UserId") != null)
            return RedirectToAction("Index", "Home");

        return View(new RegisterViewModel());
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
            return View(model);
        }

        if (!model.AgreeToTerms)
        {
            ModelState.AddModelError("AgreeToTerms", "You must agree to the Terms of Service.");
            return View(model);
        }

        // Check database for existing email
        if (_context.Users.Any(u => u.Email.ToLower() == model.Email.ToLower()))
        {
            ModelState.AddModelError("Email", "An account with this email already exists.");
            return View(model);
        }

        var newUser = new User
        {
            FullName = model.FullName,
            Email = model.Email,
            PasswordHash = PasswordHasher.HashPassword(model.Password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        // Auto login after registration
        HttpContext.Session.SetString("UserId", newUser.Id.ToString());
        HttpContext.Session.SetString("UserName", newUser.FullName);
        HttpContext.Session.SetString("UserEmail", newUser.Email);

        return RedirectToAction("Index", "Home");
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}
