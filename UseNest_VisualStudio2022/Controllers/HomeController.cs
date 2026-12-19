using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UseNest.Data;
namespace UseNest.Controllers;
public class HomeController : BaseController
{
    private readonly UseNestContext db;
    public HomeController(UseNestContext context)=>db=context;
    public async Task<IActionResult> Index()
    {
        if(!SignedIn)return RequireLogin();
        var items=await db.FoodItems.Where(x=>x.UserId==CurrentUserId && x.IsActive).ToListAsync();
        foreach(var item in items) item.Status=GetStatus(item.ExpirationDate);
        await db.SaveChangesAsync();
        ViewBag.Total=items.Count; ViewBag.Near=items.Count(x=>x.Status=="Near Expiry");
        ViewBag.Expired=items.Count(x=>x.Status=="Expired");
        ViewBag.Reminders=items.Where(x=>x.Status=="Near Expiry").ToList();
        return View();
    }
    public static string GetStatus(DateTime date)
    { var days=(date.Date-DateTime.Today).Days; return days<0?"Expired":days<=3?"Near Expiry":"Fresh"; }
}
