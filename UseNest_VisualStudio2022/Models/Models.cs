using System.ComponentModel.DataAnnotations;
namespace UseNest.Models;

public class AppUser
{
    public int Id {get;set;}
    [Required, StringLength(100)] public string FirstName {get;set;} = "";
    [Required, StringLength(100)] public string LastName {get;set;} = "";
    [Required, EmailAddress, StringLength(255)] public string Email {get;set;} = "";
    [Required] public string PasswordHash {get;set;} = "";
    public int ReminderDays {get;set;} = 3;
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
}
public class FoodCategory { public int Id {get;set;} public string Name {get;set;} = ""; public string? Description {get;set;} }
public class StorageLocation { public int Id {get;set;} public string Name {get;set;} = ""; public string? Description {get;set;} }
public class FoodItem
{
    public int Id {get;set;} public int UserId {get;set;} public AppUser? User {get;set;}
    [Required, StringLength(150)] public string Name {get;set;} = "";
    public int CategoryId {get;set;} public FoodCategory? Category {get;set;}
    public int LocationId {get;set;} public StorageLocation? Location {get;set;}
    [Range(0.01,999999)] public decimal Quantity {get;set;}
    [Required] public string Unit {get;set;} = "pcs";
    [DataType(DataType.Date)] public DateTime DateAdded {get;set;} = DateTime.Today;
    [DataType(DataType.Date)] public DateTime ExpirationDate {get;set;}
    public string Status {get;set;} = "Fresh";
    public bool IsActive {get;set;} = true;
}
public class FoodAction
{
    public int Id {get;set;} public int ItemId {get;set;} public FoodItem? Item {get;set;}
    public int UserId {get;set;} public string ActionType {get;set;} = "";
    public decimal ActionQuantity {get;set;} public DateTime ActionDate {get;set;} = DateTime.Now;
    public string? Notes {get;set;}
}
public class Reminder
{
    public int Id {get;set;} public int UserId {get;set;} public int ItemId {get;set;}
    public DateTime ReminderDate {get;set;} public string Message {get;set;} = "";
    public bool IsRead {get;set;}
}
