# Usta (أسطى) — Repository Documentation

Version 2.0 · 9 December 2026. The full rules for contributors and agents are in [`AGENTS.md`](../AGENTS.md).

## Stack

| Part | Choice |
| --- | --- |
| Web | ASP.NET Core MVC, .NET 8, Razor views, Bootstrap 5.1, jQuery validation, lucide icons, Alexandria font (all local, no CDN) |
| Data | SQL Server (LocalDB in development), Entity Framework Core 8 Code First, Fluent API |
| Identity | ASP.NET Core Identity with cookies, roles Customer / Technician / Admin, Google sign-in, authenticator-app 2FA |
| Validation | FluentValidation 11 for the main forms, Data Annotations for the rest |
| Payments | Stripe.net: Checkout (card), signed webhook, Connect Express (withdrawals), test mode only |
| Email | Gmail SMTP (`SmtpEmailService`) |
| Tests | xUnit, Moq, SQLite in memory (103 tests) |
| CI / CD | GitHub Actions: `ci.yml` (build + tests), `cd.yml` (publish to MonsterASP.NET with Web Deploy) |

## Solution layout

```
.github/workflows/ci.yml     build + tests on every push to main and every pull request
.github/workflows/cd.yml     publish to MonsterASP after CI passes on main
TechnicianPlatformSolution.slnx
TechnicianPlatform/          Web: Controllers, Views, ViewModels, Validators, Authorization, Helpers, Resources, wwwroot
TechnicianPlatform.BLL/      Business: Services (business rules), Interfaces, DTOs, Helpers
TechnicianPlatform.DAL/      Data: Entities, Enums, Context, Configurations, Migrations, Repositories
TechnicianPlatform.Tests/    xUnit tests: Services, Repositories, Web
SRS/  Classes/  UI-UX/  Project-Management/  Repository/   documentation
```

Layer rules: a controller calls a service interface, never the DbContext; a service calls repositories; business rules (BR-xx) live in services with the rule number in a comment; queries live in repositories; everything is registered as Scoped.

## Run locally

1. Install the .NET 8 SDK and SQL Server LocalDB (comes with Visual Studio).
2. Apply the database: `dotnet ef database update --project TechnicianPlatform.DAL --startup-project TechnicianPlatform` (or `Update-Database` in the Package Manager Console with Default project = `TechnicianPlatform.DAL`).
3. Add the secrets (User Secrets of `TechnicianPlatform`, never in Git), for example: `dotnet user-secrets set "Email:Password" "..." --project TechnicianPlatform`.

   | Key | Used for |
   | --- | --- |
   | `AdminRegistration:Code` | Code needed to register an Admin |
   | `Email:Password` | Gmail App Password |
   | `Authentication:Google:ClientId`, `Authentication:Google:ClientSecret` | Google sign-in (the button is hidden without them) |
   | `Stripe:SecretKey`, `Stripe:PublishableKey` | Stripe test keys |
   | `Stripe:WebhookSecret` | `whsec_...` printed by `stripe listen` |

4. Run: `dotnet run --project TechnicianPlatform` (or F5 in Visual Studio with `TechnicianPlatform` as startup project). Site: https://localhost:7132.
5. For card payments: `stripe listen --forward-to https://localhost:7132/payments/stripe/webhook --skip-verify`. Test card 4242 4242 4242 4242.
6. First Admin: set the secret `AdminRegistration:Code` (User Secrets, ask the team for it), then open `/register/admin` and type that code.
7. Tests: `dotnet test TechnicianPlatform.Tests`.

Migrations: `InitialCreate`, `TaskaMvp`, `BusinessFeatures`, `StripePayments`, `Wallets`, `RevenueCommission`. After pulling a new migration, run `Update-Database` on every machine.

## Deployment (MonsterASP.NET, free plan)

- `cd.yml` runs after CI succeeds on `main` (or by hand from the Actions tab), runs `dotnet publish` and sends the output with Web Deploy. `App_Data` and `wwwroot/uploads` are never touched by a deploy.
- GitHub Actions secrets: `MONSTERASP_SITE` (site id, `siteXXXXX`), `MONSTERASP_PASSWORD` (Web Deploy password).
- Site settings are MonsterASP environment variables (`:` written as `__`): `ASPNETCORE_ENVIRONMENT=Production`, `ConnectionStrings__DefaultConnection`, `AdminRegistration__Code`, `Email__Password`, `Email__SiteUrl`, `Stripe__SecretKey`, `Stripe__PublishableKey`, `Stripe__WebhookSecret`, `Authentication__Google__ClientId`, `Authentication__Google__ClientSecret`.
- In Production the app applies pending migrations at startup and keeps the sign-in cookie keys in `App_Data/keys`.
- Stripe: add a webhook endpoint `https://<site>/payments/stripe/webhook` (event `checkout.session.completed`) in the Stripe dashboard and put its `whsec_...` in `Stripe__WebhookSecret`.
- Google: add `https://<site>/signin-google` to the OAuth client's redirect URIs.
- Free plan limits: HTTPS by support ticket, may not send email, the site sleeps after 3 hours without visits.

## Branding note

The product shown to users is Usta / أسطى. Code names (solution, projects, namespaces, `taska_theme`, the `taska:two_factor` claim, migrations) keep the old name on purpose, so existing databases and browsers keep working.
