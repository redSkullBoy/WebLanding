using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebLanding.Services;

namespace WebLanding.Controllers;

[Authorize]
public abstract class AdminBaseController(ILandingCacheService landingCache) : Controller
{
    protected virtual bool InvalidateLandingCacheOnPost => true;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var mustChangePassword = string.Equals(
            User.FindFirstValue("MustChangePassword"), "true", StringComparison.Ordinal);
        if (mustChangePassword)
        {
            var controller = context.RouteData.Values["controller"]?.ToString();
            if (!string.Equals(controller, "AdminSettings", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AdminError"] = "Смените временный пароль, чтобы продолжить работу в админке.";
                context.Result = new RedirectToActionResult("Index", "AdminSettings", null);
                return;
            }
        }

        base.OnActionExecuting(context);
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (InvalidateLandingCacheOnPost && HttpMethods.IsPost(context.HttpContext.Request.Method))
            landingCache.Invalidate();

        base.OnActionExecuted(context);
    }

    protected void SetFirstModelError(string fallback)
    {
        var firstError = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
        TempData["AdminError"] = firstError ?? fallback;
    }
}
