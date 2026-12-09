# Usta (أسطى) — API & Endpoints Documentation

Usta is an **ASP.NET Core MVC** application (.NET 8). It has no separate Web API (out of scope in the SRS): the endpoints below are MVC routes that return HTML pages, except the ones marked **JSON** (used by the chat and the notification bell through polling) and the **Stripe webhook**.

Generated from the controllers in `TechnicianPlatform/Controllers` and the custom routes in `TechnicianPlatform/Program.cs`.

## Conventions

- Base URL: `https://localhost:7132` locally, or the hosted site.
- Authentication: ASP.NET Core Identity cookie. Without it, every page except the welcome page, login and registration redirects to `/login` (BR-01).
- Authorization: roles `Customer`, `Technician`, `Admin`; resource checks make sure a user only opens his own requests, documents and photos (404/403 otherwise).
- Every `POST` form carries an anti-forgery token. A POST with an Id in the form and in the route returns `400 Bad Request` when they differ.
- Lists use `page` (page size 10) and an optional `status` filter.
- Responses: `200` page, `302` redirect after a successful POST (Post/Redirect/Get), `400` invalid input, `401/302` to login, `403` access denied, `404` not found.

**Total endpoints: 114**

## Authentication & account

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/login` | Public | Sign-in page / sign in with email or phone and password (lockout after 5 failures) | `string? returnUrl` |
| `POST` | `/login` | Public | Sign-in page / sign in with email or phone and password (lockout after 5 failures) | `LoginViewModel model` |
| `GET` | `/login/2fa` | Public | Authenticator-app code step of sign-in | `bool rememberMe, string? returnUrl` |
| `POST` | `/login/2fa` | Public | Authenticator-app code step of sign-in | `LoginWith2faViewModel model` |
| `GET` | `/login/recovery` | Public | Sign in with a one-time recovery code | `string? returnUrl` |
| `POST` | `/login/recovery` | Public | Sign in with a one-time recovery code | `LoginWithRecoveryCodeViewModel model` |
| `GET` | `/register` | Public | Customer registration form / create a customer account |  |
| `POST` | `/register` | Public | Customer registration form / create a customer account | `RegisterCustomerViewModel model` |
| `GET` | `/register/technician` | Public | Technician registration (starts Pending, BR-03) |  |
| `POST` | `/register/technician` | Public | Technician registration (starts Pending, BR-03) | `RegisterTechnicianViewModel model` |
| `GET` | `/register/admin` | Public | Admin registration with the secret admin code |  |
| `POST` | `/register/admin` | Public | Admin registration with the secret admin code | `RegisterAdminViewModel model` |
| `GET` | `/forgot-password` | Public | Request a password-reset email link (limited 5/hour) |  |
| `POST` | `/forgot-password` | Public | Request a password-reset email link (limited 5/hour) | `ForgotPasswordViewModel model` |
| `GET` | `/reset-password` | Public | Set a new password from the email link | `string? email, string? code` |
| `POST` | `/reset-password` | Public | Set a new password from the email link | `ResetPasswordViewModel model` |
| `POST` | `/login/google` | Public | Start Google sign-in | `string? returnUrl` |
| `GET` | `/login/google/callback` | Public | Google returns here after sign-in | `string? returnUrl, string? remoteError` |
| `POST` | `/login/google/complete` | Public | First Google sign-in: complete the account (phone number) | `ExternalLoginViewModel model` |
| `GET` | `/account/delete` | Signed in | Close own account with the password (data kept) |  |
| `POST` | `/account/delete` | Signed in | Close own account with the password (data kept) | `DeleteAccountViewModel model` |
| `GET` | `/account/restore` | Public | Ask the Admins to restore a closed account |  |
| `POST` | `/account/restore` | Public | Send the restore request |  |
| `POST` | `/logout` | Signed in | Sign out |  |
| `GET` | `/access-denied` | Public | Access denied page |  |

## Two-factor sign-in

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/two-factor` | Signed in | Two-factor status |  |
| `GET` | `/two-factor/setup` | Signed in | Set up authenticator app (QR + key) |  |
| `POST` | `/two-factor/setup` | Signed in | Set up authenticator app (QR + key) | `TwoFactorSetupViewModel model` |
| `GET` | `/two-factor/recoverycodes` | Signed in | Show recovery codes |  |
| `POST` | `/two-factor/regeneraterecoverycodes` | Signed in | Create 10 new recovery codes |  |
| `POST` | `/two-factor/disable` | Signed in | Turn 2FA off (not for Admins) |  |

## Home & search

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/` | Public | Welcome page (signed out) / technician search by category, name and location (signed in) | `TechnicianSearchViewModel model` |
| `POST` | `/language` | Public | Switch Arabic / English (cookie) | `string culture, string? returnUrl` |
| `GET` | `/privacy` | Public | Privacy page |  |
| `GET` | `/home/error` | Public | Error page |  |

## Profiles

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/profile` | Signed in | Redirects to the own profile |  |
| `GET` | `/profile/customerprofile` | Signed in | Own customer profile |  |
| `GET` | `/profile/editcustomer` | Signed in | Edit customer data |  |
| `POST` | `/profile/editcustomer` | Signed in | Edit customer data | `EditCustomerProfileViewModel model` |
| `GET` | `/profile/technicianprofile` | Signed in | Own technician profile |  |
| `GET` | `/profile/edittechnician` | Signed in | Edit basic data (goes to Admin review, BR-08) |  |
| `POST` | `/profile/edittechnician` | Signed in | Edit basic data (goes to Admin review, BR-08) | `EditTechnicianProfileViewModel model` |
| `GET` | `/technicians/{id}` | Signed in | Technician public profile with rating, services, cancellations and no-shows | `int id` |
| `GET` | `/profile/manageservices` | Signed in | Technician services and prices |  |
| `POST` | `/profile/addservice` | Signed in | Add a service with a price | `AddTechnicianServiceViewModel model` |
| `POST` | `/profile/removeservice/{id}` | Signed in | Remove a service | `int id` |
| `GET` | `/profile/manageworkinghours` | Signed in | Working hours per day (required to appear in search) |  |
| `POST` | `/profile/manageworkinghours` | Signed in | Working hours per day (required to appear in search) | `ManageWorkingHoursViewModel model` |
| `POST` | `/profile/uploadportfoliophoto` | Signed in | Upload a work photo (1 MB) | `UploadPortfolioPhotoViewModel model` |
| `POST` | `/profile/removeportfoliophoto/{id}` | Signed in | Delete a work photo | `int id` |
| `POST` | `/profile/uploaddocument` | Signed in | Upload national ID / certificate (1 MB) | `UploadDocumentViewModel model` |
| `GET` | `/profile/photo/{id}` | Signed in | Work photo file (technician, Admins, his customers) | `int id` |
| `GET` | `/profile/document/{id}` | Signed in | Private document (owner and Admins) | `int id` |

## Service requests & payments

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/requests/new` | Customer | New service request form / send it (working hours, not busy, no debt) | `int technicianId` |
| `POST` | `/requests/new` | Customer | New service request form / send it (working hours, not busy, no debt) | `CreateServiceRequestViewModel model` |
| `GET` | `/requests` | Customer | Customer's requests, filter by Status | `RequestStatus? status, int page` |
| `GET` | `/jobs` | Technician | Technician's requests ordered by status | `RequestStatus? status, int page` |
| `GET` | `/requests/{id}` | Signed in | Request page: status, chat, photos, actions | `int id, int? paid` |
| `POST` | `/requests/{id}/propose` | Technician | Technician proposes appointment + estimated price | `ProposeAppointmentViewModel model, int id` |
| `POST` | `/requests/{id}/confirm` | Customer | Customer confirms the appointment → Scheduled | `int id` |
| `GET` | `/requests/photos/{id}` | Signed in | Request photo (request parties and Admins) | `int id` |
| `POST` | `/requests/{id}/reject` | Technician | Technician rejects a Pending request | `int id` |
| `POST` | `/requests/{id}/start` | Technician | Technician arrived → InProgress | `int id` |
| `GET` | `/requests/{id}/complete` | Technician | Complete the job with the final price | `int id` |
| `POST` | `/requests/{id}/complete` | Technician | Complete the job with the final price | `CompleteJobViewModel model, int id` |
| `GET` | `/requests/{id}/cancel` | Signed in | Cancel with an optional reason (BR-12, BR-13) | `int id` |
| `POST` | `/requests/{id}/cancel` | Signed in | Cancel with an optional reason (BR-12, BR-13) | `CancelRequestViewModel model, int id` |
| `GET` | `/requests/{id}/rate` | Customer | Rate 1–5 stars once after completion (BR-14) | `int id` |
| `POST` | `/requests/{id}/rate` | Customer | Rate 1–5 stars once after completion (BR-14) | `RateServiceRequestViewModel model, int id` |
| `GET` | `/requests/{id}/payment` | Customer | Choose cash or card; card goes to Stripe Checkout | `int id` |
| `POST` | `/requests/{id}/payment` | Customer | Choose cash or card; card goes to Stripe Checkout | `SimulatedPaymentViewModel model, int id` |
| `POST` | `/requests/{id}/confirmcash` | Technician | Technician confirms the cash amount received | `int id, decimal amountReceived` |
| `POST` | `/payments/stripe/webhook` | Anonymous | Stripe signed webhook (checkout.session.completed) — saves the payment |  |

## Chat (JSON)

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/chat/messages` | Customer, Technician · JSON | JSON: chat messages after a given id (polled every 4 s) | `int serviceRequestId, int afterId` |
| `POST` | `/chat/send` | Customer, Technician · JSON | JSON: send a chat message (contact details refused, BR-17) | `int serviceRequestId, string body` |

## Notifications

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/notifications` | Signed in | Notifications list | `int page` |
| `GET` | `/notifications/count` | Signed in · JSON | JSON: unread notifications count (polled every 30 s) |  |
| `GET` | `/notifications/open/{id}` | Signed in | Open a notification and go to its link | `int id` |
| `POST` | `/notifications/markallread` | Signed in | Mark all notifications read |  |

## Wallet

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/wallet` | Customer, Technician | Wallet balance and entries | `int page, int? added, int? setup` |
| `POST` | `/wallet/topup` | Customer, Technician | Top up the wallet by card (Stripe) | `decimal amount` |
| `POST` | `/wallet/setuppayouts` | Customer, Technician | Create Stripe Connect Express account |  |
| `POST` | `/wallet/withdraw` | Customer, Technician | Withdraw wallet balance (Stripe Connect, test mode) | `decimal amount` |

## Complaints

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/complaints` | Customer, Technician | Own complaints and the complaint form |  |
| `POST` | `/complaints/create` | Customer, Technician | Submit a complaint (BR-15) | `CreateComplaintViewModel model` |

## Technician account status

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/account-status` | Technician | Technician approval status |  |
| `POST` | `/account-status/reapply` | Technician | Re-apply after rejection (after 7 days) |  |

## Admin

| Method | Route | Access | Description | Parameters |
|---|---|---|---|---|
| `GET` | `/admin` | Admin | Admin statistics dashboard (OQ-15) |  |
| `GET` | `/admin/requests` | Admin | All service requests, filter by Status, page size 10 | `RequestStatus? status, int page` |
| `GET` | `/admin/requestdetails/{id}` | Admin | One request with chat and payment | `int id` |
| `GET` | `/admin/customers` | Admin | List / search customers | `string? searchTerm, int page` |
| `POST` | `/admin/setcustomeractive/{id}` | Admin | Deactivate or reactivate a customer | `int id, bool isActive, string? searchTerm, int page` |
| `GET` | `/admin/technicians` | Admin | Technicians filtered by approval status | `ApprovalStatus? status, int page` |
| `GET` | `/admin/technician/{id}` | Admin | Technician review page with documents | `int id` |
| `POST` | `/admin/approvetechnician/{id}` | Admin | Approve a technician (needs a national ID, BR-07) | `int id` |
| `POST` | `/admin/rejecttechnician/{id}` | Admin | Reject (7-day wait to re-apply, BR-09) | `int id` |
| `POST` | `/admin/suspendtechnician/{id}` | Admin | Suspend a technician (hidden from search, BR-04) | `int id` |
| `POST` | `/admin/reactivatetechnician/{id}` | Admin | Reactivate a suspended technician | `int id` |
| `GET` | `/admin/editrequests` | Admin | Pending profile edit requests (BR-08) | `int page` |
| `POST` | `/admin/approveeditrequest/{id}` | Admin | Approve a profile edit | `int id, int page` |
| `POST` | `/admin/rejecteditrequest/{id}` | Admin | Reject a profile edit | `int id, int page` |
| `GET` | `/admin/categories` | Admin | Service categories list / edit form | `int? editId` |
| `POST` | `/admin/savecategory` | Admin | Add or update a category | `CategoryFormViewModel model, int? id` |
| `GET` | `/admin/payments` | Admin | All payments with commission | `int page` |
| `GET` | `/admin/cashreviews` | Admin | Cash amounts marked NeedsReview | `int page` |
| `GET` | `/admin/technicianpayments/{id}` | Admin | A technician's card vs cash payments | `int id` |
| `POST` | `/admin/markcashreviewed/{id}` | Admin | Mark a cash amount reviewed | `int id, string? note, int page` |
| `GET` | `/admin/reviews` | Admin | All ratings | `int page` |
| `GET` | `/admin/complaints` | Admin | Complaints filtered by status | `ComplaintStatus? status, int page` |
| `GET` | `/admin/complaint/{id}` | Admin | One complaint | `int id` |
| `POST` | `/admin/respondcomplaint/{id}` | Admin | Admin response and action, closes it (BR-16) | `RespondComplaintViewModel model, int id` |
| `GET` | `/admin/restorerequests` | Admin | Accounts asking to be restored | `int page` |
| `POST` | `/admin/restoreaccount/{id}` | Admin | Accept a restore request | `int id, int page` |
| `GET` | `/admin/log` | Admin | Admin decisions log (read only) | `int? adminId, AdminActionType? action, int page` |

## Stripe webhook payload

`POST /payments/stripe/webhook` receives the raw JSON event from Stripe with the `Stripe-Signature` header. The signature is checked with `Stripe:WebhookSecret`; only `checkout.session.completed` is handled (a request payment, once per request — `Payment.StripeSessionId` is unique — or a wallet top-up). Returns `200` on success, `400` otherwise.

Local testing:

```
stripe listen --forward-to https://localhost:7132/payments/stripe/webhook --skip-verify
```
