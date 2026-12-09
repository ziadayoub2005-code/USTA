using System.Globalization;
using FluentValidation;
using FluentValidation.AspNetCore;
using TechnicianPlatform.Validators;
using TechnicianPlatform.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.EntityFrameworkCore;
using TechnicianPlatform;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.BLL.Services;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
// Adds "two-factor on" to the sign-in cookie (read by AccountGateFilter without a database query).
.AddClaimsPrincipalFactory<AccountClaimsPrincipalFactory>();

// Every minute the sign-in cookie is checked against the database: a deleted account, or one whose
// security stamp changed (for example when the Admin deactivates it), is signed out right away.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/access-denied";
});

// "Remember this device" after the two-factor code: the code is not asked again on this device for 30 days.
builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(
    IdentityConstants.TwoFactorRememberMeScheme, options => options.ExpireTimeSpan = TimeSpan.FromDays(30));

// Google sign-in: turned on only when the team has put the Client ID and Secret in User Secrets
// (Authentication:Google:ClientId and Authentication:Google:ClientSecret). Without them the Google button is hidden.
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    builder.Services.AddAuthentication().AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        // Google comes back to /signin-google (the redirect URI registered in Google Cloud Console).
    });
}

// Session (server-side state, like the course demo): keeps the customer's last search and last location.
// Ends after 30 minutes without activity.
builder.Services.AddMemoryCache(); // per-IP limits (forgot password)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Resource-based authorization: policies whose decision needs the record itself (checked in the controller
// with IAuthorizationService.AuthorizeAsync(User, resource, policy) after the record is loaded).
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthPolicies.RequestParty, policy => policy.Requirements.Add(new RequestPartyRequirement()));
    options.AddPolicy(AuthPolicies.DocumentOwnerOrAdmin, policy => policy.Requirements.Add(new DocumentOwnerOrAdminRequirement()));
    options.AddPolicy(AuthPolicies.PortfolioViewer, policy => policy.Requirements.Add(new PortfolioViewerRequirement()));
});
builder.Services.AddScoped<IAuthorizationHandler, RequestPartyHandler>();
builder.Services.AddScoped<IAuthorizationHandler, DocumentOwnerOrAdminHandler>();
builder.Services.AddScoped<IAuthorizationHandler, PortfolioViewerHandler>();

// Every generated link is lowercase (/admin/technicians instead of /Admin/Technicians).
builder.Services.AddRouting(options => options.LowercaseUrls = true);


// Admin self-registration code ("AdminRegistration:Code"). It is a secret: User Secrets on each machine,
// an environment variable (AdminRegistration__Code) on the hosted site. Without it no Admin can register.
builder.Services.AddSingleton(builder.Configuration.GetSection("AdminRegistration").Get<AdminRegistrationSettings>() ?? new AdminRegistrationSettings());

// Gmail SMTP ("Email" in appsettings.json; the App Password only in User Secrets as Email:Password).
builder.Services.AddSingleton(builder.Configuration.GetSection("Email").Get<EmailSettings>() ?? new EmailSettings());

// Request timeouts and appointment limits ("Requests" in appsettings.json: 30 minutes to answer, 30 minutes late = no-show, 7 days ahead).
builder.Services.AddSingleton(builder.Configuration.GetSection("Requests").Get<RequestSettings>() ?? new RequestSettings());

// Commission (team decision): 10% from the technician, no customer fee ("Commission" in appsettings.json).
builder.Services.AddSingleton(builder.Configuration.GetSection("Commission").Get<CommissionSettings>() ?? new CommissionSettings());

// Card payments through Stripe Checkout, test mode ("Stripe" section; SecretKey and WebhookSecret only in User Secrets).
builder.Services.AddSingleton(builder.Configuration.GetSection("Stripe").Get<StripeSettings>() ?? new StripeSettings());

// Repositories (DAL): data access only. Scoped like the DbContext they share.
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITechnicianProfileRepository, TechnicianProfileRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
builder.Services.AddScoped<IProfileEditRequestRepository, ProfileEditRequestRepository>();
builder.Services.AddScoped<ITechnicianDocumentRepository, TechnicianDocumentRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IComplaintRepository, ComplaintRepository>();
builder.Services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IAdminActionLogRepository, AdminActionLogRepository>();

// Register BLL Services (N-Tier Architecture & Separation of Concerns)
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<ITechnicianStatusService, TechnicianStatusService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<ITechnicianSearchService, TechnicianSearchService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ITwoFactorService, TwoFactorService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IPaymentGateway, StripePaymentGateway>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Arabic / English interface (NFR-05). Texts live in Resources/SharedResource.ar.resx; English is the key itself.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews(options =>
    {
        // Required fields are declared explicitly ([Required] or FluentValidation), so MVC does not add
        // its own hidden "required" rule to non-nullable strings (that would show a second message).
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

        // Before every page: an Admin without two-factor sign-in -> /two-factor/setup.
        options.Filters.Add<AccountGateFilter>();
    })
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)));

// MVC's own model-binding messages (for example a letter typed in a number field) in the interface language.
builder.Services.AddOptions<MvcOptions>().Configure<IStringLocalizerFactory>((options, factory) =>
{
    var L = factory.Create(typeof(SharedResource));
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => L["The value '{0}' is not valid.", value]);
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => L["The value '{0}' is not valid.", value]);
    messages.SetUnknownValueIsInvalidAccessor(field => L["The value is not valid."]);
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => L["The value is not valid."]);
    messages.SetValueIsInvalidAccessor(value => L["The value '{0}' is not valid.", value]);
    messages.SetValueMustBeANumberAccessor(field => L["Please enter a valid number."]);
    messages.SetNonPropertyValueMustBeANumberAccessor(() => L["Please enter a valid number."]);
    messages.SetValueMustNotBeNullAccessor(value => L["This field is required."]);
    messages.SetMissingBindRequiredValueAccessor(field => L["This field is required."]);
    messages.SetMissingKeyOrValueAccessor(() => L["This field is required."]);
    messages.SetMissingRequestBodyRequiredValueAccessor(() => L["This field is required."]);
});

// FluentValidation for the forms in /Validators (registration, technician profile, services, completing a job,
// working hours). The other forms keep their DataAnnotations: both run, DataAnnotations are NOT disabled.
builder.Services.AddValidatorsFromAssemblyContaining<RegisterCustomerViewModelValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// The interface text switches between English and Arabic (UI culture), while numbers and dates always use
// the "en" format: this keeps Gregorian dates and "." as decimal separator in prices for both languages.
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = new[] { new CultureInfo("en") };
    options.SupportedUICultures = new[] { new CultureInfo("en"), new CultureInfo("ar") };
    // The chosen language is kept in a cookie.
    options.RequestCultureProviders = new List<IRequestCultureProvider> { new CookieRequestCultureProvider() };
});

// Keeps the sign-in cookie keys in App_Data/keys, so users stay signed in when the hosted site restarts.
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys")));

var app = builder.Build();

// On the hosted site (Production) pending EF Core migrations are applied at startup,
// so every deploy brings the database up to date. Locally the team keeps using Update-Database.
if (!app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
}

// Work photos used to be saved in the public wwwroot/uploads/portfolio. They are now private (App_Data/portfolio,
// served by /profile/photo/{id} after an authorization check), so any old file is moved there once at startup.
var oldPortfolio = Path.Combine(app.Environment.WebRootPath, "uploads", "portfolio");
if (Directory.Exists(oldPortfolio))
{
    var newPortfolio = Path.Combine(app.Environment.ContentRootPath, "App_Data", "portfolio");
    Directory.CreateDirectory(newPortfolio);
    foreach (var file in Directory.GetFiles(oldPortfolio))
    {
        var target = Path.Combine(newPortfolio, Path.GetFileName(file));
        if (File.Exists(target)) File.Delete(file); else File.Move(file, target);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Security headers on every response: the site cannot be shown inside another site's frame (clickjacking),
// the browser does not guess file types, and other sites only see our domain in the Referer.
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Frame-Options"] = "DENY";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

#region Custom routes
// Friendly URLs like most sites use: lowercase, short words, the resource name then its id
// (/login, /technicians/12, /requests/45, /admin/technicians). Order matters: the first route that matches wins,
// so the custom routes come before the default one. A page without a custom route keeps its default URL.

// Account
app.MapControllerRoute(name: "login", pattern: "login", defaults: new { controller = "Account", action = "Login" });
app.MapControllerRoute(name: "logout", pattern: "logout", defaults: new { controller = "Account", action = "Logout" });
app.MapControllerRoute(name: "register", pattern: "register", defaults: new { controller = "Account", action = "RegisterCustomer" });
app.MapControllerRoute(name: "register-technician", pattern: "register/technician", defaults: new { controller = "Account", action = "RegisterTechnician" });
app.MapControllerRoute(name: "register-admin", pattern: "register/admin", defaults: new { controller = "Account", action = "RegisterAdmin" });
app.MapControllerRoute(name: "access-denied", pattern: "access-denied", defaults: new { controller = "Account", action = "AccessDenied" });
app.MapControllerRoute(name: "login-2fa", pattern: "login/2fa", defaults: new { controller = "Account", action = "LoginWith2fa" });
app.MapControllerRoute(name: "login-recovery", pattern: "login/recovery", defaults: new { controller = "Account", action = "LoginWithRecoveryCode" });
app.MapControllerRoute(name: "login-google", pattern: "login/google", defaults: new { controller = "Account", action = "ExternalLogin" });
app.MapControllerRoute(name: "login-google-callback", pattern: "login/google/callback", defaults: new { controller = "Account", action = "ExternalLoginCallback" });
app.MapControllerRoute(name: "login-google-complete", pattern: "login/google/complete", defaults: new { controller = "Account", action = "ExternalLoginConfirmation" });
app.MapControllerRoute(name: "forgot-password", pattern: "forgot-password", defaults: new { controller = "Account", action = "ForgotPassword" });
app.MapControllerRoute(name: "reset-password", pattern: "reset-password", defaults: new { controller = "Account", action = "ResetPassword" });
app.MapControllerRoute(name: "two-factor", pattern: "two-factor/{action=Index}", defaults: new { controller = "TwoFactor" });
app.MapControllerRoute(name: "account-delete", pattern: "account/delete", defaults: new { controller = "Account", action = "DeleteAccount" });
app.MapControllerRoute(name: "account-restore", pattern: "account/restore", defaults: new { controller = "Account", action = "RestoreAccount" });

// Site
app.MapControllerRoute(name: "language", pattern: "language", defaults: new { controller = "Home", action = "SetLanguage" });
app.MapControllerRoute(name: "privacy", pattern: "privacy", defaults: new { controller = "Home", action = "Privacy" });

// Technicians (public profile)
app.MapControllerRoute(name: "technician-profile", pattern: "technicians/{id:int}", defaults: new { controller = "Profile", action = "PublicProfile" });

// Service requests
app.MapControllerRoute(name: "request-new", pattern: "requests/new", defaults: new { controller = "ServiceRequest", action = "Create" });
app.MapControllerRoute(name: "requests", pattern: "requests", defaults: new { controller = "ServiceRequest", action = "CustomerRequests" });
app.MapControllerRoute(name: "jobs", pattern: "jobs", defaults: new { controller = "ServiceRequest", action = "TechnicianJobs" });
app.MapControllerRoute(name: "request-details", pattern: "requests/{id:int}", defaults: new { controller = "ServiceRequest", action = "Details" });
app.MapControllerRoute(name: "request-photo", pattern: "requests/photos/{id:int}", defaults: new { controller = "ServiceRequest", action = "Photo" });
app.MapControllerRoute(name: "request-action", pattern: "requests/{id:int}/{action}", defaults: new { controller = "ServiceRequest" });

// Profile, account status, complaints, chat
app.MapControllerRoute(name: "profile", pattern: "profile/{action=Index}/{id?}", defaults: new { controller = "Profile" });
app.MapControllerRoute(name: "account-status", pattern: "account-status/{action=Index}", defaults: new { controller = "TechnicianStatus" });
app.MapControllerRoute(name: "complaints", pattern: "complaints/{action=Index}", defaults: new { controller = "Complaint" });
app.MapControllerRoute(name: "chat", pattern: "chat/{action}", defaults: new { controller = "Chat" });
app.MapControllerRoute(name: "wallet", pattern: "wallet/{action=Index}", defaults: new { controller = "Wallet" });
app.MapControllerRoute(name: "notifications", pattern: "notifications/{action=Index}/{id?}", defaults: new { controller = "Notifications" });

// Admin
app.MapControllerRoute(name: "admin", pattern: "admin/{action=Dashboard}/{id?}", defaults: new { controller = "Admin" });

// Default route: everything else keeps working with /Controller/Action/id.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
#endregion

app.Run();
