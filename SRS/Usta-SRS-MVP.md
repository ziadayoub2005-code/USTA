# Usta (أسطى) — Software Requirements Specification (MVP)

Version 2.0 · 9 December 2026 · replaces "Technician Services Platform — SRS (MVP)" (Taska, 10 November 2026)

Usta is a web platform where a signed-in customer picks a service category, shares his location and sees the approved technicians nearest to him, then sends a request, agrees on an appointment and a price in the chat, pays (cash or card) and rates the job. An Admin reviews every technician before he becomes visible and supervises the platform.

Graduation project: 6 students, 3 weeks, built from scratch in .NET. The final demo shows the three roles (Customer, Technician, Admin) working end to end.

What changed since version 1 (team decisions): the product name is Usta / أسطى (was Taska); there is no OTP; requests are agreed in the chat with an appointment and an estimated price ("Accepted" no longer exists); requests expire or become NoShow; real card payment through Stripe in test mode replaced the simulated page; a 10% commission and wallets were added; notifications, Google sign-in, two-factor sign-in, account deletion with restore and the Admin decisions log were added; phone numbers are never shown.

## 1. Scope

| Feature | Phase | Note |
| --- | --- | --- |
| Registration and login by email or phone, no OTP | MVP | Every account is usable as soon as it is created |
| Google sign-in, two-factor sign-in (authenticator app), password reset by email link | MVP | 2FA required for Admins |
| Arabic and English interface, light and dark theme | MVP | Arabic is right to left |
| Technician profile: data, one specialty, services and prices, work area, location, photos, working hours | MVP | Working hours are required to appear in search |
| National ID and certificates uploaded for Admin review | MVP | |
| Admin review: approve, reject, suspend, reactivate; profile edits go back to review | MVP | Re-apply 7 days after a rejection |
| Nearby search by category, name and browser location, nearest first | MVP | Straight-line distance |
| Request lifecycle: send, agree on an appointment in the chat, start, complete, cancel, expire, no-show | MVP | |
| In-app chat inside a request | MVP | Contact details are refused |
| Notifications: bell and email | MVP | |
| Payment: cash confirmed by the technician, or card through Stripe Checkout | MVP | Test mode only, no real money |
| 10% commission from the technician, wallets, top-up and withdrawal through Stripe | MVP | |
| Ratings, complaints with Admin response | MVP | |
| Admin management, statistics and decisions log | MVP | Several Admins |
| Account deletion with Admin restore | MVP | Data is kept |
| Saved customer addresses | Later | Postponed by the team |
| Live (real money) payments | Out of scope | |
| Google Maps (map display, road distance), recorded calls, mobile app, Web API | Out of scope | |

## 2. Actors

| Actor | Description | Main abilities |
| --- | --- | --- |
| Guest | Visitor without an account | Welcome page, registration and login only |
| Customer | Person who needs a service | Search nearby, view profiles, send and cancel requests, chat, pay, rate, complain, wallet |
| Technician | Independent provider with one specialty (no company accounts) | Build a profile, upload documents, wait for approval, handle requests, chat, confirm cash, wallet, complain |
| Admin | Platform supervisor; several can exist, each registered with the admin code | Review technicians, manage categories, users, requests, edit requests, payments, reviews, complaints, cash reviews, restore accounts, statistics, decisions log |

## 3. Functional requirements

### 3.1 Accounts and access

| ID | Requirement |
| --- | --- |
| FR-01 | A customer registers with full name, email, phone number and password, and is signed in right away. |
| FR-02 | A technician registers as an independent provider with his specialty and starts as Pending. |
| FR-03 | Removed (team decision): no OTP and no email confirmation; every account is confirmed when it is created. |
| FR-04 | A user signs in with email or phone number and password; 5 wrong passwords lock the account for 15 minutes. |
| FR-05 | A user signs out. |
| FR-06 | A guest who opens any page other than welcome, login or registration is sent to login. |
| FR-07 | A user switches the interface between Arabic and English, and between light and dark themes. |
| FR-44 | A user signs in with Google; a first-time Google user completes his phone number and becomes a Customer. |
| FR-45 | A user resets a forgotten password through an emailed link (at most 5 emails per hour per browser). |
| FR-46 | A user turns on two-factor sign-in with an authenticator app (QR code, 10 recovery codes, remember device 30 days). Admins must use it. |
| FR-47 | A user deletes his account with his password; signing in again asks the Admins to restore it. |
| FR-48 | An Admin registers himself with the admin code from the settings. |

### 3.2 Technician profile

| ID | Requirement |
| --- | --- |
| FR-08 | The technician creates and edits his profile: name, one specialty, bio, work area, contact number (never shown to customers). |
| FR-09 | The technician sets his location (latitude/longitude or "use my location"). |
| FR-10 | The technician adds, edits and removes his services and prices. |
| FR-11 | The technician uploads and removes photos of his work. |
| FR-12 | The technician sets his working hours for each day; without them he does not appear in search. |
| FR-13 | The technician uploads his national ID and certificates for Admin review. |
| FR-14 | The technician sees his account status: Pending, Approved, Rejected or Suspended. |
| FR-15 | Removed: there are no company accounts. |
| FR-16 | An edit to the basic data of an approved profile waits for Admin review; customers see the old data until it is approved. Services, prices, hours and photos apply at once. |
| FR-17 | A rejected technician re-applies 7 days after the decision. |

### 3.3 Customer

| ID | Requirement |
| --- | --- |
| FR-18 | The customer chooses a category, types a name or shares his browser location. |
| FR-19 | The system lists approved, available technicians, nearest first, with "Available now", "Busy now" or "Outside working hours", 10 per page. |
| FR-20 | The customer opens a technician's profile: data, services, prices, photos, ratings, cancellations, missed appointments and working hours. |
| FR-21 | The customer sends a request with the problem, his location, up to 3 photos and "as soon as possible" or a time inside the technician's hours up to 7 days ahead. |
| FR-22 | The customer lists his requests with their status. |
| FR-23 | The customer cancels a request (reason optional). |
| FR-24 | The customer rates a completed request once, 1 to 5 stars with a comment. |
| FR-25 | The customer submits a complaint and sees the Admin's response. |

### 3.4 Technician jobs

| ID | Requirement |
| --- | --- |
| FR-26 | An approved technician lists the requests sent to him (Pending, Scheduled, InProgress first). |
| FR-27 | The technician proposes an appointment and an estimated price in the chat, or rejects the request; the customer confirms the proposal and the request becomes Scheduled. |
| FR-28 | The technician starts a Scheduled request when he arrives. |
| FR-29 | The technician completes a started request and records the final price. |
| FR-30 | The technician cancels a request (reason optional). |
| FR-31 | The technician submits a complaint and sees the Admin's response. |
| FR-49 | A Pending request with no answer in 30 minutes becomes Expired; a Scheduled request not started 30 minutes after its time becomes NoShow. |

### 3.5 Communication

| ID | Requirement |
| --- | --- |
| FR-32 | Customer and technician exchange text messages inside a request, from sending until it ends (read only afterwards). |
| FR-50 | Users get notifications on a bell (unread count) and a notifications page; important events also send an email. |

### 3.6 Administration

| ID | Requirement |
| --- | --- |
| FR-33 | The Admin lists technicians waiting for review and opens their documents. |
| FR-34 | The Admin approves or rejects a technician. |
| FR-35 | The Admin suspends and reactivates a technician. |
| FR-36 | The Admin creates and edits categories. |
| FR-37 | The Admin lists, searches, deactivates and reactivates customers. |
| FR-38 | The Admin lists all requests. |
| FR-39 | The Admin lists reviews. |
| FR-40 | The Admin responds to each complaint and records the action. |
| FR-41 | The Admin sees statistics: customers, technicians, requests by state, total revenue, latest requests. |
| FR-42 | More than one Admin account can exist. |
| FR-51 | Every Admin decision is written to a read-only log with the Admin, the target and the time. |
| FR-52 | The Admin approves account restore requests. |
| FR-53 | The Admin reviews cash amounts lower than the estimated or final price and can suspend the technician. |

### 3.7 Payment and wallets

| ID | Requirement |
| --- | --- |
| FR-43 | After completion the customer pays the final price by card on Stripe Checkout, or chooses cash and the technician confirms the amount received. |
| FR-54 | The platform takes 10% of every payment from the technician; the customer pays no fee. |
| FR-55 | Every customer and technician has a wallet with its history; a card payment adds final price − 10% to the technician's wallet; cash adds −10%. |
| FR-56 | A user tops up his wallet by card and withdraws to his Stripe Connect (Express) account. |

## 4. Business rules

| ID | Rule |
| --- | --- |
| BR-01 | Without an account a person cannot search or view profiles. |
| BR-02 | Removed: no OTP; an account is usable as soon as it is created. |
| BR-03 | A new technician starts as Pending and is not shown to customers. |
| BR-04 | Only approved, non-suspended technicians with an active account and working hours appear in search and can receive requests. |
| BR-05 | A technician has exactly one specialty. |
| BR-06 | Removed: every technician is independent. |
| BR-07 | The Admin approves a technician only when the national ID and certificates match his data; a national ID is required. |
| BR-08 | Edits to basic data of an approved profile go to Admin review; services, prices, hours and photos do not. |
| BR-09 | A rejected technician can re-apply only 7 days after the decision. |
| BR-10 | Search results are ordered by straight-line (Haversine) distance, nearest first. |
| BR-11 | Pending → Scheduled, Rejected or Expired; Scheduled → InProgress or NoShow; InProgress → Completed. |
| BR-12 | Customer and technician can cancel while the request is Pending, Scheduled or InProgress. |
| BR-13 | A technician's cancellations after Pending and his no-shows are counted and shown next to his rating; his stars do not change. |
| BR-14 | Only the customer rates, only after Completed, only once, 1 to 5 stars. |
| BR-15 | Customers and technicians can complain. |
| BR-16 | Every complaint needs an Admin response and an action before it is closed. |
| BR-17 | Contact happens only in the request chat; messages with phone numbers, emails, links or other apps are refused and reported to the Admins. |
| BR-18 | Payment is cash confirmed by the technician or card through Stripe Checkout (test mode); a card payment is saved only from Stripe's signed webhook; 10% commission from the technician. |
| BR-19 | A user whose wallet is below zero cannot send or receive new requests until he tops up; a customer with an unpaid completed request cannot send a new one. |

## 5. Non-functional requirements

| ID | Category | Requirement |
| --- | --- | --- |
| NFR-01 | Platform | ASP.NET Core MVC on .NET 8, SQL Server, ASP.NET Core Identity with cookies. |
| NFR-02 | Architecture | N-Tier (Web, BLL, DAL) with EF Core 8 Code First; no microservices, no Clean Architecture. |
| NFR-03 | Access control | Each role reaches only its pages; request pages only for their two parties and Admins. |
| NFR-04 | Security | Hashed passwords (8+ chars, upper, lower, digit, symbol), lockout, 2FA, secrets only in User Secrets or host settings. |
| NFR-05 | Localization | Arabic (RTL) and English. |
| NFR-06 | External services | No paid API; location from the browser; Stripe in test mode; Gmail SMTP. |
| NFR-07 | Delivery | 6 students, 3 weeks; unit tests run in CI on GitHub; CD publishes to free hosting (MonsterASP.NET). |

## 6. Open questions

| ID | Question / decision |
| --- | --- |
| OQ-02 | Decided: no OTP at all. |
| OQ-04 | Decided: the technician enters his location; no maximum distance. |
| OQ-06 | Decided: 7 days, no stored rejection reason. |
| OQ-08 | Decided: no answer in 30 minutes → Expired. |
| OQ-09 | Decided: no phone number is shown; chat only. |
| OQ-11 | Decided: Admins self-register with the admin code; customers are deactivated, not deleted. |
| OQ-12 | Decided: complaint statuses Open and Closed; the action is free text; the request link is optional. |
| OQ-13 | Decided: the Admin does not hide ratings. |
| OQ-15 | Decided: dashboard counts as in FR-41. |
| OQ-16 | Decided: only interface labels (and the five seeded categories) are translated. |
| OQ-17 | Open: saved addresses for customers (postponed). |
