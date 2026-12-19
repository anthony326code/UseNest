using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UseNest.Data;
using UseNest.Models;

namespace UseNest.Controllers;
public class AccountController : Controller
{
    private readonly UseNestContext db;
    private readonly PasswordHasher<AppUser> hasher = new();
    public AccountController(UseNestContext context) => db=context;

    [HttpGet] public IActionResult Register() => View(new AppUser());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(AppUser model, string password)
    {
        ModelState.Remove(nameof(model.PasswordHash));
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8) ModelState.AddModelError("","Password must be at least 8 characters.");
        if (await db.Users.AnyAsync(x=>x.Email==model.Email)) ModelState.AddModelError("Email","Email already registered.");
        if (!ModelState.IsValid) return View(model);
        model.PasswordHash=hasher.HashPassword(model,password);
        db.Users.Add(model); await db.SaveChangesAsync();
        HttpContext.Session.SetInt32("UserId",model.Id);
        HttpContext.Session.SetString("UserName",model.FirstName);
        return RedirectToAction("Index","Home");
    }
    [HttpGet] public IActionResult Login() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email,string password)
    {
        var user=await db.Users.SingleOrDefaultAsync(x=>x.Email==email);
        if(user==null || hasher.VerifyHashedPassword(user,user.PasswordHash,password)==PasswordVerificationResult.Failed)
        { ViewBag.Error="Invalid email or password."; return View(); }
        HttpContext.Session.SetInt32("UserId",user.Id);
        HttpContext.Session.SetString("UserName",user.FirstName);
        return RedirectToAction("Index","Home");
    }
    public IActionResult Logout(){ HttpContext.Session.Clear(); return RedirectToAction("Login"); }
}
