# Usta (أسطى) — Backlog

Version 2.0 · 9 December 2026. Every task with its epic, priority, status, acceptance criteria and dependency.

## EPC-01 · Accounts and security (Critical)

Registration, login by email or phone, Google sign-in, password reset, two-factor sign-in, lockout, account deletion and restore.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-101 | Customer and technician registration | Web / BLL / DAL | Critical | Done | Email, phone and password validated; signed in right away; no OTP | None |
| UST-102 | Login by email or phone with lockout | Web / BLL | Critical | Done | 5 wrong passwords lock for 15 minutes; deactivated or deleted accounts refused | UST-101 |
| UST-103 | Google sign-in | Web | Medium | Done | Button shown only with keys; first-time user completes phone and becomes Customer | UST-101 |
| UST-104 | Forgot and reset password by email link | Web / BLL | High | Done | Same message whether the email exists; 5 emails per hour; ends a lockout | UST-101 |
| UST-105 | Two-factor sign-in with authenticator app | Web / BLL | High | Done | QR + key, 10 recovery codes, remember device 30 days; required for Admins | UST-102 |
| UST-106 | Account deletion and Admin restore | Web / BLL / DAL | Medium | Done | Password required; data kept; not with an open request or for the last Admin | UST-102 |
| UST-107 | Admin self-registration with admin code | Web / BLL | High | Done | Wrong code refused; new Admin must set up 2FA | UST-105 |

## EPC-02 · Technician profile and Admin review (Critical)

Profile, specialty, services, photos, working hours, documents, approval, edit review, re-apply.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-201 | Technician profile, location and contact number | Web / BLL / DAL | Critical | Done | One specialty; contact number never shown to customers | UST-101 |
| UST-202 | Services, prices, portfolio photos and working hours | Web / BLL / DAL | Critical | Done | Apply at once without review; photos jpg/png/webp up to 5 MB | UST-201 |
| UST-203 | National ID and certificates upload | Web / DAL | Critical | Done | Saved outside wwwroot; opened only by owner and Admins | UST-201 |
| UST-204 | Admin approve, reject, suspend, reactivate | Web / BLL | Critical | Done | National ID required before approval; decision logged | UST-203 |
| UST-205 | Profile edit review and 7-day re-apply | Web / BLL / DAL | High | Done | Old data stays visible until the edit is approved | UST-204 |

## EPC-03 · Nearby search (Critical)

Search by category, name and browser location, distance, availability, paging, saved search.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-301 | Search by category, name and location | Web / BLL / DAL | Critical | Done | Filter, search, sort, page in that order; 10 per page | UST-204 |
| UST-302 | Distance and availability status | DAL / BLL | High | Done | Haversine in SQL Server; Available now / Busy now / Outside working hours | UST-301 |
| UST-303 | Keep last search and location in Session | Web | Low | Done | Restored on a plain visit for 30 minutes | UST-301 |
| UST-1101 | Saved customer addresses | Web / BLL / DAL | Low | Backlog | Postponed by the team | UST-301 |

## EPC-04 · Service requests (Critical)

Send, agree on an appointment in the chat, start, complete, cancel, expiry and no-show.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-401 | Send a request with photos and preferred time | Web / BLL / DAL | Critical | Done | Only inside working hours, not busy, up to 7 days, up to 3 photos | UST-302 |
| UST-402 | Appointment proposal and confirmation | Web / BLL | Critical | Done | Estimated price required; confirmation makes the request Scheduled | UST-401 |
| UST-403 | Start, complete with final price, cancel | Web / BLL | Critical | Done | Status moves only as BR-11; cancellations after Pending counted | UST-402 |
| UST-404 | Expiry and no-show | BLL | High | Done | 30 minutes without answer → Expired; 30 minutes late → NoShow | UST-402 |

## EPC-05 · Chat and notifications (High)

Request chat with contact filter, notifications bell and email.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-501 | Request chat with contact filter | Web / BLL | High | Done | Polling every 4 seconds; phone, email, links refused and Admins notified | UST-401 |
| UST-502 | Notifications bell and email | Web / BLL / DAL | High | Done | Unread count every 30 seconds; important events emailed | UST-401 |

## EPC-06 · Payments and wallets (Critical)

Stripe Checkout, signed webhook, cash confirmation, 10% commission, wallets, top-up, withdrawal, debt blocking, cash review.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-601 | Stripe Checkout card payment | Web / BLL | Critical | Done | Amount = final price; card data never reaches Usta | UST-403 |
| UST-602 | Signed Stripe webhook saves the payment | Web / BLL / DAL | Critical | Done | checkout.session.completed only; one payment per request | UST-601 |
| UST-603 | Cash confirmation by the technician | Web / BLL | High | Done | Technician types the amount; low amounts marked for review | UST-403 |
| UST-604 | 10% commission and wallets | BLL / DAL | Critical | Done | Card: wallet + price − 10%; cash: wallet − 10% | UST-602 |
| UST-605 | Wallet top-up and withdrawal through Stripe | Web / BLL | High | Done | Top-up by Checkout; withdrawal to Connect Express | UST-604 |
| UST-606 | Debt blocking and Admin cash review | BLL / Web | High | Done | Negative wallet blocks new requests; Admin reviews low cash | UST-604 |

## EPC-07 · Ratings and complaints (High)

One rating per completed request, complaints with Admin response and action.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-701 | Rating after completion | Web / BLL | High | Done | Customer only, once, 1-5 stars | UST-403 |
| UST-702 | Complaints with Admin response and action | Web / BLL / DAL | High | Done | Open / Closed; request link optional | UST-101 |

## EPC-08 · Administration (High)

Dashboard statistics, categories, customers, requests, payments, reviews, decisions log.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-801 | Admin dashboard statistics | Web / BLL | Medium | Done | Customers, technicians, requests by state, revenue, latest requests | UST-403 |
| UST-802 | Manage categories, customers, requests, reviews, payments | Web / BLL | High | Done | Paged lists; customers deactivated not deleted | UST-801 |
| UST-803 | Admin decisions log | Web / BLL / DAL | Medium | Done | Every decision saved with Admin, target and time; read only | UST-204 |

## EPC-09 · Localization and brand (Medium)

Arabic RTL and English, light and dark themes, Usta rebrand.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-901 | Arabic RTL and English interface | Web | High | Done | Everything translated; user content stays as typed | None |
| UST-902 | Light and dark themes | Web | Low | Done | CSS variables; choice kept in localStorage | None |
| UST-903 | Rebrand from Taska to Usta | Web | Medium | Done | New logo, navy and yellow, Alexandria font, name from resx | UST-901 |

## EPC-10 · Quality and delivery (High)

Unit tests, CI, CD, hosting and documentation.

| Key | Task | Module | Priority | Status | Acceptance criteria | Depends on |
| --- | --- | --- | --- | --- | --- | --- |
| UST-1001 | Unit tests for business rules | Tests | High | Done | 103 xUnit tests with SQLite in memory | None |
| UST-1002 | CI on GitHub Actions | DevOps | High | Done | Build and test on every push to main and every pull request | UST-1001 |
| UST-1003 | CD to MonsterASP.NET | DevOps | High | In Progress | Publish after CI passes on main; migrations applied at startup | UST-1002 |
| UST-1004 | HTTPS, Stripe webhook and Google URI on the hosted site | DevOps | High | To Do | Live site on HTTPS; card payment and Google sign-in work online | UST-1003 |
| UST-1005 | Documentation updated for Usta | Docs | Medium | Done | SRS, classes, UI/UX, project management, README | UST-903 |
| UST-1006 | New UI screenshots for the Usta brand | Docs | Low | To Do | Screenshots PDF of every MVP screen | UST-1003 |
