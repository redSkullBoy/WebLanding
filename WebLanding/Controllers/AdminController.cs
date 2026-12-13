using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebLanding.Controllers;

[Authorize]
public class AdminController : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction("Index", "AdminLeads");

    [HttpGet]
    public IActionResult Settings() => RedirectToAction("Index", "AdminSettings");

    [HttpGet]
    public IActionResult Content() => RedirectToAction("Brand", "AdminContent");
}
