using System.Security.Claims;
using GarmentsOrderAndShipmentTrackingManagementSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GarmentsOrderAndShipmentTrackingManagementSystem.Controllers;

public class AccountController : Controller
{
    private readonly GarmentsTrackingDbContext _context;
    private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

    public AccountController(GarmentsTrackingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var loginInput = model.UserNameOrEmail.Trim();
        var user = await _context.ApplicationUsers
            .FirstOrDefaultAsync(u => u.UserName == loginInput || u.Email == loginInput);

        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid credentials or inactive account.");
            return View(model);
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Invalid credentials or inactive account.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new("FullName", user.FullName)
        };

        if (user.BuyerId.HasValue)
        {
            claims.Add(new Claim("BuyerId", user.BuyerId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = model.RememberMe });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userName = model.UserName.Trim();
        var email = model.Email.Trim();

        if (await _context.ApplicationUsers.AnyAsync(u => u.UserName == userName))
        {
            ModelState.AddModelError(nameof(model.UserName), "This username is already taken.");
            return View(model);
        }

        if (await _context.ApplicationUsers.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already registered.");
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var buyer = new Buyer
        {
            CompanyName = model.CompanyName.Trim(),
            ContactPerson = model.FullName.Trim(),
            Email = email,
            Phone = model.Phone.Trim(),
            Address = model.Address.Trim(),
            IsActive = true
        };

        _context.Buyers.Add(buyer);
        await _context.SaveChangesAsync();

        var user = new ApplicationUser
        {
            FullName = model.FullName.Trim(),
            Email = email,
            UserName = userName,
            Role = "Buyer",
            BuyerId = buyer.BuyerId,
            IsActive = true
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _context.ApplicationUsers.Add(user);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "Registration successful! You can now sign in with your account.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
