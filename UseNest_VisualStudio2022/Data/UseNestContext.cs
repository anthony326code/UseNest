using Microsoft.EntityFrameworkCore;
using UseNest.Models;

namespace UseNest.Data;
public class UseNestContext : DbContext
{
    public UseNestContext(DbContextOptions<UseNestContext> options) : base(options) { }
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<FoodCategory> Categories => Set<FoodCategory>();
    public DbSet<StorageLocation> Locations => Set<StorageLocation>();
    public DbSet<FoodItem> FoodItems => Set<FoodItem>();
    public DbSet<FoodAction> FoodActions => Set<FoodAction>();
    public DbSet<Reminder> Reminders => Set<Reminder>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>().ToTable("USER").HasIndex(x => x.Email).IsUnique();
        b.Entity<FoodCategory>().ToTable("FOOD_CATEGORY");
        b.Entity<StorageLocation>().ToTable("STORAGE_LOCATION");
        b.Entity<FoodItem>().ToTable("FOOD_ITEM").HasOne(x=>x.User).WithMany().HasForeignKey(x=>x.UserId);
        b.Entity<FoodAction>().ToTable("FOOD_ACTION").HasOne(x=>x.Item).WithMany().HasForeignKey(x=>x.ItemId);
        b.Entity<Reminder>().ToTable("REMINDER");
        b.Entity<FoodCategory>().HasData(
            new FoodCategory{Id=1,Name="Dairy"}, new FoodCategory{Id=2,Name="Fruits & Vegetables"},
            new FoodCategory{Id=3,Name="Meat & Seafood"}, new FoodCategory{Id=4,Name="Grains"},
            new FoodCategory{Id=5,Name="Canned & Packaged"}, new FoodCategory{Id=6,Name="Other"});
        b.Entity<StorageLocation>().HasData(
            new StorageLocation{Id=1,Name="Refrigerator"}, new StorageLocation{Id=2,Name="Freezer"},
            new StorageLocation{Id=3,Name="Pantry"});
    }
}
