# UseNest - Visual Studio 2022

## Requirements
- Visual Studio 2022 (ASP.NET and web development workload)
- .NET 8 SDK
- MySQL Server 8.x (or compatible MySQL server)
- Optional: MySQL Workbench

## Setup
1. Extract the ZIP and open `UseNest.csproj` in Visual Studio 2022.
2. Start MySQL Server.
3. Open `appsettings.json` and replace `YOUR_MYSQL_PASSWORD` with your MySQL root password. You can instead create a dedicated MySQL user and use that account.
4. Open **Tools > NuGet Package Manager > Package Manager Console**.
5. Run:
   `Add-Migration InitialCreate`
   `Update-Database`
   These commands create `usenest_db` and the tables through Entity Framework migrations. If the migration command is unavailable, ensure the EF Core tools are installed with `dotnet tool install --global dotnet-ef`.
6. Press F5. Register a user, then add food items and test the inventory functions.

## Included requirements
- Registration and login (passwords are hashed).
- Food item data entry and inventory display.
- Edit and soft-delete food items.
- Food transaction: Consumed / Donated / Discarded. A database transaction inserts FOOD_ACTION and reduces FOOD_ITEM quantity atomically. The transaction has two actors: Household User and UseNest System.
- Dashboard counts and near-expiry reminders (in website).
- Each user's food items and actions are isolated by user ID.

## Notes
- Near Expiry is currently defined as an expiration date from today through the next 3 days. Change the `<=3` rule in `HomeController.GetStatus` if your instructor specifies a different reminder period.
- Email and SMS notifications are not included, consistent with the documentation's initial-version scope.
- Statuses are date-based only; they do not determine food safety.
- The app uses Bootstrap from a CDN, so internet access is needed for Bootstrap styling. Core functionality still works without it.
- For production deployment, use HTTPS, secure cookie settings, secret-managed connection strings, and stronger account protections.
