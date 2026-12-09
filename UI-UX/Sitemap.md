# Usta (أسطى) — Sitemap

Version 2.0 · 9 December 2026 · taken from the routes in `TechnicianPlatform/Program.cs`. URLs are lowercase, short, resource then id. The default `{controller}/{action}/{id?}` route still works.

## Public (guest)

| URL | Page |
| --- | --- |
| `/` | Welcome page (signed-in users go to their home) |
| `/login` | Login (email or phone + password), Google button |
| `/login/2fa`, `/login/recovery` | Two-factor code or recovery code |
| `/login/google`, `/login/google/callback`, `/login/google/complete` | Google sign-in and first-time completion |
| `/register` | Customer registration |
| `/register/technician` | Technician registration |
| `/register/admin` | Admin registration with the admin code |
| `/forgot-password`, `/reset-password` | Password reset by email link |
| `/privacy` | Privacy |
| `/language` | Switch Arabic / English |
| `/access-denied` | Access denied |

## Every signed-in user

| URL | Page |
| --- | --- |
| `/notifications` | Notifications list; `/notifications/count` feeds the bell |
| `/two-factor`, `/two-factor/setup` | Two-factor settings |
| `/wallet` | Wallet balance, history, top-up, withdraw |
| `/complaints` | My complaints and new complaint |
| `/account/delete` | Delete account |
| `/account/restore` | Ask to restore a deleted account |
| `/requests/{id}` | Request details (only its customer, technician and Admins) |
| `/requests/{id}/{action}` | Request actions (cancel, propose, confirm, start, complete, pay, confirm cash, rate) |
| `/requests/photos/{id}` | Request photo (parties and Admins only) |
| `/chat/...` | Chat messages of a request |

## Customer

| URL | Page |
| --- | --- |
| `/` (home) | Search technicians by category, name and location |
| `/technicians/{id}` | Technician public profile |
| `/requests/new` | New request |
| `/requests` | My requests |

## Technician

| URL | Page |
| --- | --- |
| `/account-status` | Approval status, re-apply |
| `/profile/...` | Profile, services, photos, working hours, documents |
| `/jobs` | Requests sent to me |

## Admin (`/admin/...`)

| URL | Page |
| --- | --- |
| `/admin` | Dashboard and statistics |
| `/admin/technicians` | Technicians to review, approve / reject / suspend / reactivate |
| `/admin/editrequests` | Profile edits waiting for review |
| `/admin/categories` | Categories |
| `/admin/customers` | Customers, deactivate / reactivate |
| `/admin/requests` | All requests |
| `/admin/payments` | Payments |
| `/admin/cashreviews` | Cash amounts to review |
| `/admin/technicianpayments/{id}` | One technician's payments |
| `/admin/reviews` | Reviews |
| `/admin/complaints` | Complaints and responses |
| `/admin/restorerequests` | Account restore requests |
| `/admin/log` | Admin decisions log |

## Stripe

| URL | Use |
| --- | --- |
| `POST /payments/stripe/webhook` | Stripe's signed webhook (`checkout.session.completed`); the only place a card payment is saved |
