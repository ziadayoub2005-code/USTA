# AGENTS.md

Instructions for any agent working on Taska. It records what the SRS (MVP), the Classes Specifications and the team decided, and how the code is built today. Anything not written here has no team decision yet: do not invent an answer for it; ask the team.

## Project

Taska is a web platform where a logged-in customer picks a service category, shares his location and sees approved technicians nearest to him, then sends a request, chats and rates. An Admin reviews every technician before he becomes visible and supervises the platform.

Graduation project: 6 students, 3 weeks, built from scratch. The final demo must show all three roles (Customer, Technician, Admin) working end to end.

## Source of truth

- SRS (MVP): https://claude.ai/artifact/NtAyLp819oGLeEM67ngMQQ
  FR-01 to FR-43 (FR-15 removed), BR-01 to BR-18 (BR-06 removed), NFR-01 to NFR-07, OQ-01 to OQ-16.
- Classes Specifications: https://claude.ai/artifact/MtDBuGsCNziZYLBJnBAsFr
  The classes with attributes, validation, relationships and the FR/BR each serves.
- Usta versions in this repository (version 2.0, 9 December 2026, updated from the code and the decisions below): `SRS/Usta-SRS-MVP.md` (+ PDF), `Classes/Usta-Classes-Specifications.md` (+ PDF), `UI-UX/` (UI-UX, Sitemap, User-Flows), `Project-Management/`, `Repository/Repository-Documentation.md`. The old Taska PDFs and screenshots were removed; new Usta screenshots are still to do.

Status of both documents: draft, waiting for team approval. Where this file and the documents differ, the team decision recorded here wins.

## Working rules for agents

- Do not take any decision on your own. Before every change, say what you will change and why, show the code before and after, and wait for approval.
- Talk to the team in Arabic. Code, comments and identifiers are in English.
- Work only inside the project folder. Do not search the rest of the machine.
- Do not add folders, layers or patterns nobody asked for. A folder exists only if it holds code.
- Keep the UI files and the logo as they are. Ask before touching the design.
- Brand (team decision, December 2026): the product name shown to users is now **Usta / أسطى** (it was Taska). The logo keeps the "H" idea, every letter is a tool: U sink-trap pipe, S cable with plug, T hammer, A ladder. Files in `wwwroot/images` (`usta-logo.svg`, `usta-logo-white.svg`, `usta-mark.svg` app icon, PNG copies, `favicon.ico`); the old `taska-*` image files are no longer used. Colors: navy `#1D2B44` and yellow `#FFC400`; main buttons are yellow with navy text; in dark mode the interactive color is yellow. Font: Alexandria (Arabic + Latin). The tape-measure strip (`.tk-tape`) is the only decoration. All tokens are in `wwwroot/css/site.css`. The name in the interface comes from the resx key `Usta`. Code names (solution, projects, namespaces, `taska_theme`, the `taska:two_factor` claim, migrations) keep the old name on purpose.
- Never write or store a real password, App Password, API key or token. The team enters them.
- Do not push to GitHub or any remote unless the team asks in that conversation.
- After running the site for a test, stop it. A running instance locks the DLLs and breaks the build in Visual Studio.

## Technical decisions

- ASP.NET Core MVC on .NET 8, SQL Server (LocalDB in development), Entity Framework Core 8 Code First (NFR-01, NFR-02).
- N-Tier, three projects. No microservices, no Clean Architecture (NFR-02).
- ASP.NET Core Identity with cookie authentication. `User` extends `IdentityUser<int>`. The three roles (Customer, Technician, Admin) are Identity roles seeded with fixed Ids 1 to 3.
- Passwords are hashed by Identity: at least 8 characters with an uppercase letter, a lowercase letter, a digit and a symbol. Lockout after 5 failed logins for 15 minutes (NFR-04).
- The sign-in cookie is checked against the database every minute: a deleted account, or an account the Admin deactivates (its security stamp changes), is signed out right away.
- No OTP and no email confirmation (team decision, replaces FR-03 and BR-02): every account (customer, technician, admin, Google) is confirmed when it is created and signed in straight away.
- Email is sent through Gmail SMTP (`IEmailService` / `SmtpEmailService`, section `Email` in `appsettings.json`, sender `taska4241@gmail.com`) for the password reset link and for important notifications. The Gmail App Password is only in User Secrets (`Email:Password`) on each machine; without it no email is sent and the page says so.
- Email limits per browser (Session, like the course demo) and per IP address (memory cache, because clearing cookies resets the Session): password reset email 5 per hour.
- Forgot / reset password by an email link (`/forgot-password`, `/reset-password`). The page shows the same message whether the email exists or not. A reset also ends a lockout and confirms the email.
- Google sign-in (team decision): button on the login page, shown only when `Authentication:Google:ClientId` and `ClientSecret` are in User Secrets. A first-time Google user completes his account (phone number, same rules as registration) and becomes a Customer; an existing account with the same email gets Google linked to it. A deactivated account is refused through Google too.
- Two-factor sign-in with an authenticator app (TOTP, team decision): QR code + manual key, 10 one-time recovery codes, "remember this device" for 30 days, wrong codes count toward the same lockout. Required for Admins (an Admin without it is sent to `/two-factor/setup` on every page and cannot turn it off); optional for customers and technicians (`/two-factor`, menu link). Stored in the Identity tables (no migration).
- After a successful registration the user is signed in right away (`SignInAsync`, like the course demo).
- Notifications (team decision): table `Notifications`, a bell next to the language button with the unread count (refreshed every 30 seconds by polling, no SignalR), page `/notifications`. The text is a message key from the resx. Important events also send a short Arabic + English email with a link to `/notifications` (`Email:SiteUrl`): new request, appointment proposed / confirmed, rejected, cancelled, expired, no-show, Admin decisions on a technician account, complaint answered, account restored. A new chat message gives one unread bell notification per request (no email).
- Request timeouts (team decision, section `Requests` in `appsettings.json`): a Pending request with no answer from the technician (a chat message or a proposal) within 30 minutes becomes Expired; a proposal whose time passes unconfirmed also expires; a Scheduled request not started 30 minutes after its appointment becomes NoShow. They are processed when pages are opened (request pages, home pages, the bell count every 30 seconds), at most once every 30 seconds; no background service.
- Working hours are required (team decision): a technician without working hours does not appear in search and cannot receive requests. A request can be sent only while the technician is inside his working hours now (Egypt time) and is not busy; the customer may ask for "as soon as possible" or a time inside the technician's hours up to 7 days ahead. Busy = he has a request InProgress.
- Appointment and estimated price (team decision): the customer and the technician agree in the chat; the technician records the appointment and an estimated price (required) with "propose an appointment", the customer confirms it, and the request becomes Scheduled. The final price is still recorded at completion and is the payment amount.
- Request photos: optional, up to 3 (jpg/png/webp, 5 MB), stored in `App_Data/request-photos`, opened only by the request's parties and Admins (`/requests/photos/{id}`).
- No phone numbers are shown (team decision, replaces OQ-09): customer and technician talk only in the chat. A chat message with a phone number, an email, a link or the name of another app (WhatsApp, Telegram, ...) is refused and all Admins are notified at once (`BLL/Helpers/ChatContentFilter`).
- Account deletion (team decision): from the menu ("Delete Account"), with the password. The account is closed (`IsDeleted`), signed out everywhere and hidden from search, but every piece of data stays (name, email, phone, requests, ratings, payments). Not allowed with an open request, nor for the last Admin. Signing in again (password or Google) leads to "ask to restore"; the Admins are notified and one of them accepts it on `/admin/restorerequests`, and the account comes back with its rating and history.
- Admin decisions log (team decision): every Admin decision (technician approve / reject / suspend / reactivate, user deactivate / reactivate, edit request approve / reject, complaint response, category save, account restore) is written to `AdminActionLogs` with the Admin's name, the target and the time, in the same save as the decision. Read only, page `/admin/log` with filters by Admin and decision.
- Ratings (OQ-13, team decision): the technician sees his ratings but cannot reply; the Admin does not hide ratings; an objection goes through a complaint and the Admin decides.
- Card payment through Stripe Checkout in test mode (team decision, replaces the simulated page). The customer is sent to Stripe's page (`IPaymentGateway` / `StripePaymentGateway`, package `Stripe.net`, currency EGP, amount = final price); card data never reaches Taska. The payment is saved only by the signed webhook `POST /payments/stripe/webhook` (`checkout.session.completed`), once per request (`Payment.StripeSessionId` unique). Locally, run `stripe listen --forward-to https://localhost:7132/payments/stripe/webhook --skip-verify` and put the `whsec_...` it prints in User Secrets as `Stripe:WebhookSecret`. Test card: 4242 4242 4242 4242.
- Commission and wallets (team decision): every payment carries a 10% commission taken from the technician, which is the platform's revenue; the customer pays no fee (section `Commission` in `appsettings.json`, `CommissionSettings`, rounded to the piaster). Every customer and technician has a wallet (`WalletEntries`, balance = sum of the rows, page `/wallet`). Card: the customer pays the final price on Stripe and the technician's wallet gets final price − 10%. Cash: the customer chooses cash, pays by hand, the technician presses "I received the money" and types the amount; then −10% goes on the technician's wallet. A negative balance is a debt and is taken from any money already in the wallet: until it is paid (top-up by card through Stripe) the customer cannot send requests and the technician does not appear in search and cannot receive requests (his open requests continue). A customer with a Completed unpaid request cannot send a new one either. Withdrawals go through Stripe Connect (Express account, test mode only; the EGP amount is converted with `Stripe:EgpPerPayoutUnit` because the test platform account is in USD). All money moves inside the site through Stripe.
- Cash amount review (team decision): a cash amount below the estimated price or the final price is marked `NeedsReview`; Admins see it on `/admin/cashreviews`, compare it with the technician's card payments on `/admin/technicianpayments/{id}`, mark it reviewed (written to the Admin decisions log) and may suspend the technician.
- No paid external API, no Google Maps API. Location comes from the browser (NFR-06). The request page only links to Google Maps to view a point.
- Distance between customer and technician is straight-line (Haversine), computed in SQL Server (BR-10).
- A service request holds the problem as the customer describes it and his browser location; the technician records the final price when he completes the job, and that price is the payment amount (FR-21, FR-29, FR-43).
- Chat is in-app, inside a service request, refreshed by polling every 4 seconds (no SignalR).
- Validation: FluentValidation 11 (`FluentValidation.AspNetCore`) for registration (customer, technician, admin), technician profile edit, adding a service, completing a job and working hours. Other forms keep Data Annotations. Both run on the server and in the browser.
- Interface in Arabic (right to left) and English (NFR-05). In Arabic everything the interface shows is Arabic; in English everything is English. User content (names, descriptions, chat, comments, categories the Admin adds) stays as typed. The five seeded category names are translated.
- Security headers on every response (`Program.cs`): `X-Frame-Options: DENY`, `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`.
- Dark and light themes through CSS variables; the choice is kept in `localStorage` (`taska_theme`).
- Front-end libraries are stored locally in `wwwroot/lib` (Bootstrap 5.1, jQuery validation, lucide icons, Alexandria font, qrcodejs 1.0.0 for the 2FA QR code). No CDN.
- URLs (team decision): lowercase, short, resource then id, defined as custom routes in `Program.cs` before the default route: `/login`, `/logout`, `/register`, `/register/technician`, `/register/admin`, `/login/2fa`, `/login/recovery`, `/login/google`, `/forgot-password`, `/account/delete`, `/account/restore`, `/notifications`, `/reset-password`, `/two-factor`, `/technicians/{id}`, `/requests`, `/requests/new`, `/requests/{id}`, `/requests/{id}/{action}`, `/jobs`, `/profile/...`, `/account-status`, `/complaints`, `/chat/...`, `/admin/...`, `/privacy`, `/language`. The default `{controller}/{action}/{id?}` route still works.
- A POST whose form carries an Id also takes `[FromRoute] int id`; when they differ the action returns `BadRequest` before any database query.
- `[UniqueEmail]` and `[UniquePhone]` (custom `ValidationAttribute`, like the course demo's UniqueNameAttribute) show "already registered" under the field; they ask `IAccountService`, translate their own message, and the service still checks again when it creates the account.
- Session (team decision): the customer's last search (category, name) and last location are kept in Session (30 minutes idle) and restored on a plain visit to the home page. Turning the location off removes the saved location.
- Resource-based authorization (`IAuthorizationService` + `AuthorizationHandler`, folder `Authorization/`): `RequestParty` (only the customer or the technician of a service request), `DocumentOwnerOrAdmin` (a technician document) and `PortfolioViewer` (a work photo). Complaints have no page that shows one complaint to a user, so they need no handler.
- `AccountGateFilter` (global action filter) sends an Admin without 2FA to `/two-factor/setup`, using a claim added by `AccountClaimsPrincipalFactory` (no database query per page). Creating the authenticator key or turning 2FA on/off changes the security stamp, so the controller refreshes the sign-in cookie right after.

## Layers

| Layer | Project | Holds | May use |
|---|---|---|---|
| Presentation | `TechnicianPlatform` | Controllers, Views, ViewModels, Validators, Authorization, Helpers, Resources, `wwwroot`, `Program.cs` | BLL interfaces; DAL only for registration in `Program.cs`, Identity and entity/enum types |
| Business | `TechnicianPlatform.BLL` | Services (business rules), Interfaces, DTOs, Helpers (Egypt time, chat filter) | DAL repositories |
| Data Access | `TechnicianPlatform.DAL` | Entities, Enums, `ApplicationDbContext`, Configurations (Fluent API), Migrations, Repositories | EF Core only |

Rules:

- A controller never uses `ApplicationDbContext`. It calls a service through its interface.
- A service never uses `ApplicationDbContext`. It calls repositories. Identity work (passwords, roles) goes through `UserManager`.
- Business rules (BR-xx) live in the services, never in views or controllers. Write the rule number in a comment next to the code that applies it.
- Queries (Include, filtering, sorting, paging, search) live in the repositories.
- Repositories: `IGenericRepository<T>` / `GenericRepository<T>` (GetByIdAsync, GetAllAsync, Add, Update, Delete, SaveChangesAsync) and one specific repository per table that needs its own queries: User, TechnicianProfile, ServiceRequest, ServiceCategory, ProfileEditRequest, TechnicianDocument, Payment, Review, Complaint, ChatMessage, Notification, AdminActionLog, Wallet (RequestPhoto uses the generic repository). `Add`, `Update` and `Delete` only stage changes; `SaveChangesAsync` writes everything staged in the request. No Unit of Work.
- Paging: `ToPageAsync` in `DAL/Repositories/PageData.cs` (Count, then Skip/Take on the IQueryable). Services turn `PageData<T>` into `PagedResult<T>`. Page size is 10 everywhere.
- Everything is registered as Scoped in `Program.cs` (settings classes as Singleton).
- Messages shown to users are plain English sentences that are keys in `Resources/SharedResource.ar.resx`. Do not build messages with string interpolation. Translate `ModelState.AddModelError` messages with `this.Localize(...)`.
- Dates are stored in UTC and shown with `Helpers/DateText` (Egypt time, one format, month names in the interface language).

## Solution structure

```
.github/workflows/ci.yml     CI: build + tests on GitHub
TechnicianPlatformSolution.slnx
TechnicianPlatform/          Web (MVC)
  Controllers/  Views/  ViewModels/  Validators/  Authorization/  Helpers/  Resources/  wwwroot/
TechnicianPlatform.BLL/
  DTOs/  Interfaces/  Services/  Helpers/
TechnicianPlatform.DAL/
  Context/  Configurations/  Entities/  Enums/  Migrations/  Repositories/
TechnicianPlatform.Tests/    xUnit + Moq + SQLite in memory
  Services/  Repositories/  Web/
```

Uploaded documents are saved outside `wwwroot` (`App_Data/documents`) and served only to their owner and to Admins. Work (portfolio) photos are private too (team decision): saved in `App_Data/portfolio`, served by `/profile/photo/{id}` only to the technician, Admins and customers who have sent him a request (`PortfolioViewer` handler, rule in `ProfileService.CanViewPortfolioAsync`); others see a message. Old files in `wwwroot/uploads/portfolio` are moved there at startup. The technician can delete a work photo (the file is deleted too); documents cannot be deleted after upload (team decision). Upload limit (team decision, the lowest possible): work photos and documents 1 MB, the browser makes a photo smaller first (max 1280 px, JPEG, `data-shrink-image` in `site.js`), the server checks again; request photos 5 MB. Photos .jpg/.jpeg/.png/.webp; documents .pdf/.jpg/.jpeg/.png.

## Commands

Startup project: `TechnicianPlatform`. Never start the BLL or DAL project; they are class libraries.

- Build: `dotnet build TechnicianPlatformSolution.slnx`
- Run: Visual Studio F5 with `TechnicianPlatform` as startup project, or `dotnet run --project TechnicianPlatform`
- Add a migration (Package Manager Console, Default project = `TechnicianPlatform.DAL`): `Add-Migration <Name>`
- Update the database: `Update-Database`
- Same with the CLI: `dotnet ef migrations add <Name> --project TechnicianPlatform.DAL --startup-project TechnicianPlatform` and `dotnet ef database update --project TechnicianPlatform.DAL --startup-project TechnicianPlatform`
- Connection string: `ConnectionStrings:DefaultConnection` in `TechnicianPlatform/appsettings.json` (LocalDB `TechnicianServicesPlatform`).
- Migrations so far: `InitialCreate`, `TaskaMvp`, `BusinessFeatures`, `StripePayments`, `Wallets`, `RevenueCommission`. After pulling a new migration run `Update-Database` on every machine.

- Tests: `dotnet test TechnicianPlatform.Tests` (xUnit, Moq, SQLite in memory: a new empty database per test with the real mapping and seed data; the development database is never touched). They cover BR-04, BR-11 to BR-14, BR-18, working hours / busy / one open request, appointments, expiry and no-show, the chat filter, card payments, commission, cash confirmation, wallets and debt blocking (Stripe gateway mocked), the request repository queries, the 2FA rules, `[UniqueEmail]`/`[UniquePhone]` and the authorization handlers.
- CI (GitHub Actions, `.github/workflows/ci.yml`): on every push to `main` and every pull request, GitHub restores, builds (Release) and runs `dotnet test TechnicianPlatform.Tests`; a failing test marks the pull request red. It needs no secrets and no SQL Server.
- CD (team decision, free hosting on MonsterASP.NET, `.github/workflows/cd.yml`): after CI passes on `main` (or by hand from the Actions tab), GitHub publishes `TechnicianPlatform` and sends it with Web Deploy. GitHub secrets: `MONSTERASP_SITE` (the site id, `siteXXXXX`) and `MONSTERASP_PASSWORD` (Web Deploy password). A deploy never touches `App_Data` or `wwwroot/uploads`. On the hosted site (Production) pending migrations are applied at startup (`Database.Migrate()` in `Program.cs`) and the sign-in cookie keys are kept in `App_Data/keys`. The site's settings are MonsterASP environment variables (Scripting → Environment variables, `:` written as `__`): `ASPNETCORE_ENVIRONMENT=Production`, `ConnectionStrings__DefaultConnection`, `AdminRegistration__Code` (the admin code, kept secret), `Email__Password`, `Email__SiteUrl`, `Stripe__SecretKey`, `Stripe__PublishableKey`, `Stripe__WebhookSecret` (from a webhook endpoint added in the Stripe dashboard), `Authentication__Google__ClientId`, `Authentication__Google__ClientSecret`. The free plan: HTTPS by support ticket, may not send email, sleeps after 3 hours without visits.
- Secrets (User Secrets of `TechnicianPlatform`, stored per machine and per Windows user, never in `appsettings.json` or Git): `AdminRegistration:Code` (admin registration code), `Email:Password` (Gmail App Password), `Authentication:Google:ClientId`, `Authentication:Google:ClientSecret`, `Stripe:SecretKey`, `Stripe:PublishableKey`, `Stripe:WebhookSecret` (test mode keys only).

## Scope

In the MVP:

- Registration and login by email or phone (no OTP)
- Technician profile: data, one specialty, services and prices, work area, location, photos, working hours, contact number
- Upload of national ID and certificates for Admin review
- Admin review: approve, reject, suspend, reactivate
- Profile edits go back to review; re-apply after rejection following a waiting period
- Nearby search by category, name and browser location, sorted by distance
- Service request lifecycle: send, agree on an appointment and estimated price in the chat (or reject), start on arrival, complete, cancel; expiry and no-show
- Notifications (bell + email), Admin decisions log, account deletion with Admin restore
- Rating after a completed request
- Complaints from customers and technicians, with Admin response and action
- In-app text chat between customer and technician
- Admin management of categories, customers, technicians, requests, edit requests, payments, reviews and complaints; statistics
- Several Admin accounts, each registered with the admin code
- Payment: cash by hand (confirmed by the technician) or a card through Stripe Checkout (test mode, no real money); 10% commission from the technician (platform revenue); wallets with top-up and withdrawal through Stripe

Out of scope:

- Live (real money) payments
- Recorded in-app voice calls
- Google Maps integration (map display, road distance)
- Multi-company or multi-region operation (SaaS multi-tenancy), compounds, apartments
- Technician subscriptions, paid packages, bidding and counter-offers
- Paid ads
- Advanced reports and analytics, Kanban board, editable translations page
- Mobile application, Web API, React
- Using the platform without an account

## Roles

There are three roles. Before signing in, a person sees only the welcome page, login and registration (BR-01); every other page sends him to login.

- Customer: searches nearby, views profiles, sends and cancels requests, chats, pays (cash or card through Stripe), rates, complains.
- Technician: independent provider with one specialty; builds a profile, uploads documents, waits for approval, handles requests, chats, complains. There are no company accounts.
- Admin: reviews technicians; manages categories, customers, requests, edit requests, payments, reviews and complaints; sees statistics. More than one Admin can exist.

Admin accounts (team decision): there is no seeded Admin. An Admin registers himself at `/Account/RegisterAdmin` (link under the login page) with the admin code. The code is a secret (the repository is public): it is not in `appsettings.json`; each machine keeps it in User Secrets and the hosted site in an environment variable. Without it no Admin can register.

```
dotnet user-secrets set "AdminRegistration:Code" "<team code>" --project TechnicianPlatform
```

A wrong code is refused. The new Admin is signed in, then must set up two-factor sign-in before the Admin dashboard opens.

## Business rules

- BR-01: Without an account a person cannot search or view profiles.
- BR-02: Removed (team decision). There is no OTP; an account can be used as soon as it is created.
- BR-03: A new technician starts as Pending and is not shown to customers.
- BR-04: Only approved, non-suspended technicians appear in search and can receive requests.
- BR-05: A technician has exactly one specialty.
- BR-06: Removed. Every technician is independent; there are no company accounts.
- BR-07: The Admin approves a technician only when the national ID and certificates match the data he entered. The code requires a national ID document before approval.
- BR-08: An edit to the basic data of an approved profile (name, specialty, bio, work area, location, contact number) goes to Admin review; services, prices, working hours and photos need no review; the technician stays visible with his old data until the Admin approves the edit.
- BR-09: A rejected technician can re-apply only after a waiting period (7 days from the Admin decision).
- BR-10: Search results are ordered by distance from the customer's location, nearest first.
- BR-11 (changed by team decision): Request status moves only this way: Pending -> Scheduled (appointment confirmed), Rejected or Expired; Scheduled -> InProgress (the technician arrived) or NoShow; InProgress -> Completed. "Accepted" no longer exists.
- BR-12: Both the customer and the technician can cancel a request at any time while it is Pending, Scheduled or InProgress. A cancellation reason is optional.
- BR-13: Each time a technician cancels a request after it has left Pending, the cancellation is counted, and the count is shown on his profile next to his rating. His stars do not change. Cancelling a Pending request is not counted. A no-show is counted separately (`NoShowCount`, "missed appointments") and shown next to the rating too; the Admins are notified; the stars do not change.
- BR-14: Only the customer of a request can rate it, only after it is Completed, and only once, with 1 to 5 stars.
- BR-15: Both customers and technicians can submit complaints.
- BR-16: Every complaint must receive an Admin response and an action before it is closed.
- BR-17 (changed by team decision): Customer and technician communicate only inside the platform, through the chat of a service request (open from the moment the request is sent until it ends, read-only afterwards). Contact details are refused and reported to the Admins.
- BR-18 (changed by team decision): Payment is cash by hand, confirmed by the technician with the amount received, or a card through Stripe Checkout in test mode. The technician gives a 10% commission on every payment (the platform's revenue); the customer pays no fee. A card payment is saved only from Stripe's signed webhook and only for the final price.
- BR-19 (team decision): A customer or technician whose wallet is below zero cannot make a new transaction (send / receive requests) until money is added.

## Domain model

Classes: `WalletEntry`, `User`, `ServiceCategory`, `TechnicianProfile`, `ProfileEditRequest`, `TechnicianDocument`, `TechnicianService`, `PortfolioPhoto`, `WorkingHour`, `ServiceRequest`, `Review`, `Payment`, `Complaint`, `ChatMessage`, `Notification`, `RequestPhoto`, `AdminActionLog`.

Added fields (migration `BusinessFeatures`): `User.IsDeleted`, `DeletedAt`, `RestoreRequestedAt`; `TechnicianProfile.NoShowCount`; `ServiceRequest.PreferredAt`, `ProposedAt`, `EstimatedPrice`, `ScheduledAt`, `TechnicianRespondedAt` (all dates UTC). Migration `StripePayments`: `Payment.StripeSessionId`. Migration `Wallets`: table `WalletEntries`; `Payment.TechnicianCommission`, `NeedsReview`, `ReviewedAt`; `ServiceRequest.CashRequestedAt`; `User.StripeAccountId`. Migration `RevenueCommission`: drops `Payment.CustomerFee` and `TotalPaid` (the customer fee was removed).

Every entity has `Id` (int, primary key) and `CreatedAt` (DateTime, UTC). Mapping is Fluent API, one `IEntityTypeConfiguration` class per entity in `DAL/Configurations`. Navigation collections are `ICollection<T>`.

Enums:

- `UserRole`: Customer, Technician, Admin (stored as Identity roles, not as a column)
- `ApprovalStatus`: Pending, Approved, Rejected, Suspended
- `EditRequestStatus`: Pending, Approved, Rejected
- `DocumentType`: NationalId, Certificate
- `RequestStatus`: Pending, Scheduled, InProgress, Completed, Rejected, Cancelled, Expired, NoShow
- `AdminActionType`: the Admin decisions written to the log
- `PaymentMethod`: Cash, Card
- `ComplaintStatus`: Open, Closed
- `WalletEntryType`: CardEarning, CashCommission, TopUp, Withdrawal

A `ProfileEditRequest` holds proposed basic data only. `TechnicianService`, `PortfolioPhoto` and `WorkingHour` are edited directly and need no review (BR-08).

Seed data: the three roles and five categories (Electricity, Plumbing, Air Conditioning, Gas, Carpentry).

Attributes, validation and relationships are in the Classes Specifications; follow that document. ViewModel field names follow the entity names.

## Decisions already applied for open questions

- OQ-02: no OTP at all (registration, login and password reset). Email confirmation and password reset use email links; sign-in can add an authenticator-app code (2FA).
- OQ-04: the technician enters his location (latitude and longitude, or "use my location") in his profile. No maximum search distance. A technician without a location appears in a name search but not in a location search.
- OQ-06: waiting period 7 days. No rejection reason is stored.
- OQ-09 (changed): no phone number is shown anywhere; contact is only through the chat.
- OQ-08: a request with no answer from the technician within 30 minutes expires (see Request timeouts).
- OQ-13: the Admin does not hide ratings; objections go through complaints.
- OQ-11: Admins self-register with the admin code (see Roles). "Managing customers" = list, search, deactivate and reactivate; customers are deactivated, not deleted.
- OQ-12: complaint statuses Open and Closed; the action is free text; the link to a request is optional and must be a request of the person who complains.
- OQ-15: dashboard counts: customers, technicians, total, pending, active and completed requests, total revenue, latest requests.
- OQ-16: interface labels only (plus the five seeded category names).

## Not decided yet

- Saved addresses for customers (postponed by the team).

## Team conventions (approved)

Technician search (customer home page):

- One page and one ViewModel for the three search modes (category, name, location).
- Input names: `CategoryId`, `Latitude`, `Longitude`, `SearchTerm`, `AvailableNow`, `Page`.
- Fixed order: filter, then search, then sort, then paging.
- Only Approved technicians with an active, not deleted account and working hours appear (BR-04). Each card shows "Available now", "Busy now" or "Outside working hours"; "Available now only" filters to the first.
- Default order: nearest first when there is a location (BR-10).
- Page size 10; the first page is number 1.
- Changing the filter or the search goes back to page 1; moving between pages keeps the filter and the search.
- An empty value means the condition is not applied.
- A technician appears once, even if the word is in his name and in his services.
- No results: the same page with a message, not an error.

Forms and lists:

- One ViewModel per form, and its name stays the same from day one.
- ViewModel field names are the same as the Entity property names.
- After delivery, member 4 does not change a field name or type without telling member 6.
- The same kind of error has the same message format in every form.
- Every list uses the same page size and the same pager as the technician list (page size 10; the pager shows only the previous and next arrows).
- The filter input name is `Status`, and its values are the `RequestStatus` values.
- The technician's request list is ordered by status, then newest: Pending, Scheduled, InProgress, then all finished requests together (Completed, Rejected, Cancelled, Expired, NoShow); newest first inside each group.
