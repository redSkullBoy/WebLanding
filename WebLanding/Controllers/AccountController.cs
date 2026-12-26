using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Models;
using WebLanding.Services;
using WebLanding.ViewModel;

namespace WebLanding.Controllers;

public class AccountController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null, bool rateLimited = false)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "AdminLeads");

        if (rateLimited)
            ModelState.AddModelError(string.Empty, "Слишком много попыток входа. Пожалуйста, подождите минуту.");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var username = model.Username.Trim();
        var user = await db.AdminUsers.FirstOrDefaultAsync(u => u.Username == username);

        if (user is null || !string.Equals(user.Password, model.Password, StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            return View(model);
        }

        await AdminAuthHelper.SignInAdminAsync(HttpContext, user, model.RememberMe);

        if (user.MustChangePassword)
            return RedirectToAction("Index", "AdminSettings");

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "AdminLeads");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
