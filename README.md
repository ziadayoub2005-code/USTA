<p align="center">
  <img src="TechnicianPlatform/wwwroot/images/usta-logo.svg" alt="Usta" width="260">
</p>

# Usta (أسطى)

A web platform that connects customers with verified technicians near them. A customer picks a service (electricity, plumbing, air conditioning, gas, carpentry), shares his location and sees the approved technicians nearest to him. He sends a request, agrees on an appointment and a price in the chat, pays by card or cash, and rates the job. An Admin reviews every technician before he becomes visible and supervises the platform.

Graduation project, 6 students, 3 weeks, built from scratch in ASP.NET Core (.NET 8). Arabic and English, light and dark themes.

## Roles

| Role | What they do |
| --- | --- |
| Customer | Search nearby technicians, send and cancel requests, chat, pay (cash or card), rate, complain, wallet |
| Technician | Build a profile (services, prices, photos, working hours, documents), wait for approval, handle requests, confirm cash, wallet |
| Admin | Approve / reject / suspend technicians, manage categories, customers, requests, payments, reviews and complaints, statistics, decisions log |

## Main features

- Registration and login by email or phone, Google sign-in, password reset by email, two-factor sign-in (required for Admins)
- Nearby search by category, name and browser location, nearest first, with live availability (working hours, busy)
- Request lifecycle: Pending → Scheduled (appointment and estimated price agreed in the chat) → InProgress → Completed, with Rejected, Cancelled, Expired (30 minutes without an answer) and NoShow
- In-app chat; phone numbers, emails, links and other apps are refused and reported to the Admins
- Notifications: bell and email
- Card payments with Stripe Checkout (test mode) confirmed by a signed webhook, cash confirmed by the technician
- 10% platform commission from the technician, wallets with top-up and withdrawal (Stripe Connect)
- Ratings, complaints, account deletion with Admin restore, Admin decisions log

## Tech stack

ASP.NET Core MVC (.NET 8) · SQL Server · Entity Framework Core 8 (Code First) · ASP.NET Core Identity · FluentValidation · Stripe.net · Bootstrap 5 · xUnit + Moq · GitHub Actions (CI + CD) · MonsterASP.NET hosting

N-Tier: `TechnicianPlatform` (Web), `TechnicianPlatform.BLL` (business rules), `TechnicianPlatform.DAL` (data access), `TechnicianPlatform.Tests` (103 unit tests).

## Run it

```
dotnet ef database update --project TechnicianPlatform.DAL --startup-project TechnicianPlatform
dotnet run --project TechnicianPlatform
dotnet test TechnicianPlatform.Tests
```

Secrets (Gmail, Google, Stripe) go in User Secrets, never in Git. Full setup: [Repository documentation](Repository/Repository-Documentation.md).

## Documentation

| Document | Link |
| --- | --- |
| Requirements (SRS) | [SRS/Usta-SRS-MVP.md](SRS/Usta-SRS-MVP.md) ([PDF](SRS/Usta-SRS-MVP.pdf)) |
| Classes specifications | [Classes/Usta-Classes-Specifications.md](Classes/Usta-Classes-Specifications.md) ([PDF](Classes/Usta-Classes-Specifications.pdf)) |
| UI / UX, sitemap, user flows | [UI-UX](UI-UX/UI-UX.md) |
| Project management (backlog, Jira, Trello) | [Project-Management](Project-Management/PROJECT-MANAGEMENT.md) |
| Repository, setup and deployment | [Repository](Repository/Repository-Documentation.md) |
| Rules for contributors | [AGENTS.md](AGENTS.md) |

## Team

Hager Maher · Menna Mohamed · Sara Beshoi · Zeyad Mohamed · Loay Khalifa · Joo
