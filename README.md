# Stokvel Clean Architecture Solution

This scaffold implements an ASP.NET Core MVC Clean Architecture-style Stokvel loan system.

## Features included

- Login page using ASP.NET Core Identity.
- Owners are users in the `Owner` role.
- Loans list after login.
- CRUD loan functionality.
- Captures borrower details, borrowed amount, 30% interest, total payable and return date.
- Logs which owner gave money to which borrower.
- Payment flow:
  1. Owner captures payment received.
  2. System creates approval records for all owners.
  3. Each owner must approve.
  4. Loan status changes to `Paid` only when all owner approvals are complete.

## Projects

- `Stokvel.Domain` - entities, enums and domain objects.
- `Stokvel.Application` - business contracts and loan service.
- `Stokvel.Infrastructure` - EF Core, Identity, SQL Server and owner directory.
- `Stokvel.Web` - ASP.NET Core MVC UI, login, loan screens.

## Default seeded users

- `owner1@stokvel.local` / `Pass123!`
- `owner2@stokvel.local` / `Pass123!`

## Run commands

```bash
cd src/Stokvel.Web
dotnet restore
dotnet ef migrations add InitialCreate --project ../Stokvel.Infrastructure --startup-project .
dotnet ef database update --project ../Stokvel.Infrastructure --startup-project .
dotnet run
```

## Notes

- Connection string uses LocalDB by default. Change `src/Stokvel.Web/appsettings.json` if you use full SQL Server.
- This is a practical starter scaffold. You can add FluentValidation, MediatR/CQRS, audit tables and API endpoints on top of it if needed.
