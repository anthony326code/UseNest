using Microsoft.AspNetCore.Mvc;
namespace UseNest.Controllers;
public class BaseController : Controller
{
    protected int CurrentUserId => HttpContext.Session.GetInt32("UserId") ?? 0;
    protected bool SignedIn => CurrentUserId > 0;
    protected IActionResult RequireLogin() => RedirectToAction("Login", "Account");
}
