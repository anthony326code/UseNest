using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UseNest.Data;
using UseNest.Models;

namespace UseNest.Controllers;
public class FoodController : BaseController
{
    private readonly UseNestContext db;
    public FoodController(UseNestContext context)=>db=context;
    private async Task LoadLists(){ ViewBag.Categories=new SelectList(await db.Categories.ToListAsync(),"Id","Name"); ViewBag.Locations=new SelectList(await db.Locations.ToListAsync(),"Id","Name"); }
    public async Task<IActionResult> Index()
    {
        if(!SignedIn)return RequireLogin();
        var rows=await db.FoodItems.Include(x=>x.Category).Include(x=>x.Location).Where(x=>x.UserId==CurrentUserId && x.IsActive).OrderBy(x=>x.ExpirationDate).ToListAsync();
        foreach(var x in rows)x.Status=HomeController.GetStatus(x.ExpirationDate);
        return View(rows);
    }
    [HttpGet] public async Task<IActionResult> Create(){if(!SignedIn)return RequireLogin();await LoadLists();return View(new FoodItem{DateAdded=DateTime.Today,ExpirationDate=DateTime.Today.AddDays(7)});}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(FoodItem item)
    {
        if(!SignedIn)return RequireLogin();
        if(item.ExpirationDate.Date<item.DateAdded.Date)ModelState.AddModelError("ExpirationDate","Expiration date cannot be before date added.");
        if(!ModelState.IsValid){await LoadLists();return View(item);}
        item.UserId=CurrentUserId; item.Status=HomeController.GetStatus(item.ExpirationDate); item.IsActive=true;
        db.FoodItems.Add(item); await db.SaveChangesAsync(); TempData["Message"]="Food item added.";return RedirectToAction("Index");
    }
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {if(!SignedIn)return RequireLogin();var item=await db.FoodItems.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==CurrentUserId&&x.IsActive);if(item==null)return NotFound();await LoadLists();return View(item);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,FoodItem input)
    {
        if(!SignedIn)return RequireLogin();var item=await db.FoodItems.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==CurrentUserId&&x.IsActive);if(item==null)return NotFound();
        if(input.ExpirationDate.Date<input.DateAdded.Date)ModelState.AddModelError("ExpirationDate","Expiration date cannot be before date added.");
        if(!ModelState.IsValid){await LoadLists();return View(input);}
        item.Name=input.Name;item.CategoryId=input.CategoryId;item.LocationId=input.LocationId;item.Quantity=input.Quantity;item.Unit=input.Unit;item.DateAdded=input.DateAdded;item.ExpirationDate=input.ExpirationDate;item.Status=HomeController.GetStatus(item.ExpirationDate);
        await db.SaveChangesAsync();TempData["Message"]="Food item updated.";return RedirectToAction("Index");
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id)
    {if(!SignedIn)return RequireLogin();var item=await db.FoodItems.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==CurrentUserId);if(item!=null){item.IsActive=false;await db.SaveChangesAsync();TempData["Message"]="Food item deleted."; }return RedirectToAction("Index");}
    [HttpGet] public async Task<IActionResult> Action(int id)
    {if(!SignedIn)return RequireLogin();var item=await db.FoodItems.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==CurrentUserId&&x.IsActive);if(item==null)return NotFound();return View(item);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Action(int id,string actionType,decimal actionQuantity,string? notes)
    {
        if(!SignedIn)return RequireLogin();
        if(!new[]{"Consumed","Donated","Discarded"}.Contains(actionType))return BadRequest("Invalid action.");
        await using var tx=await db.Database.BeginTransactionAsync();
        var item=await db.FoodItems.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==CurrentUserId&&x.IsActive);
        if(item==null)return NotFound();
        if(actionQuantity<=0||actionQuantity>item.Quantity){ModelState.AddModelError("","Quantity must be greater than zero and not exceed available quantity.");return View(item);}
        db.FoodActions.Add(new FoodAction{ItemId=item.Id,UserId=CurrentUserId,ActionType=actionType,ActionQuantity=actionQuantity,ActionDate=DateTime.Now,Notes=notes});
        item.Quantity-=actionQuantity;
        if(item.Quantity==0)item.IsActive=false;
        await db.SaveChangesAsync(); await tx.CommitAsync();
        TempData["Message"]=$"{actionType} transaction recorded successfully.";return RedirectToAction("History");
    }
    public async Task<IActionResult> History()
    {if(!SignedIn)return RequireLogin();var rows=await db.FoodActions.Include(x=>x.Item).Where(x=>x.UserId==CurrentUserId).OrderByDescending(x=>x.ActionDate).ToListAsync();return View(rows);}
}
