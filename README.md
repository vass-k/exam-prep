# exam-prep

Loan management API built with ASP.NET Core Web API, EF Core, and SQL Server.

## Exam checklist: build from scratch

- [ ] **Read the task first.** List the routes, where each ID comes from, and what each response must include.
- [ ] **Create the project.** Choose **ASP.NET Core Web API** with controllers and the .NET version required by the exam.
- [ ] **Install EF Core packages.** Use matching versions of `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, and `Microsoft.EntityFrameworkCore.Tools` (for Visual Studio's Package Manager Console).
- [ ] **Create the entities.** Add `Client` and `Loan` with their fields and primary keys. Link `Client.Loans` to `Loan.Client` through `Loan.ClientId`.
- [ ] **Create `AppDbContext`.** Add `DbSet<Client> Clients` and `DbSet<Loan> Loans`. Use `DeleteBehavior.NoAction` so deleting a client cannot cascade to their loans.
- [ ] **Wire up `Program.cs`.** Put `ConnectionStrings:DefaultConnection` in configuration and register the context with `AddDbContext` and `UseSqlServer`. Check for `AddControllers()` and `MapControllers()`.
- [ ] **Create the database.** Build, then run `Add-Migration InitialCreate` and `Update-Database` in Package Manager Console. If you're running this repo and the migrations are already present, run **only** `Update-Database`.
- [ ] **Create plain DTOs.** Put validation on request DTOs. Use response DTOs to control which fields and related data are returned.
- [ ] **Build the controllers.** Add list, get by ID, create, update, and delete for `/api/clients` and `/api/loans`. In this project, PUT takes `Id` in the body and DELETE takes `?id=...`.

## Quick check before submitting

Run the app and use Postman or [exam-prep.http](exam-prep.http). This repo's HTTP profile uses `http://localhost:5075`.

- [ ] Create a client first, then create a loan using the **actual client ID** returned by POST. Save the loan ID too.
- [ ] Check both list and single-item GETs. Client GETs include `Loans` and `RemainingAmount` (sum of `TotalAmount - ReturnedAmount`, or `0` with no loans). Loan GETs and POST include `Client`; loan PUT and DELETE return just the loan fields.
- [ ] Update the returned amount and confirm the client's balance changes. Try client search (`?search=Petrov`) and loan filtering (`?clientId=...`).
- [ ] Try an ID that doesn't exist (`404`), an invalid amount (`400`), and deleting a client with a loan (`409`). Delete the loan first, then confirm the client can be deleted.
