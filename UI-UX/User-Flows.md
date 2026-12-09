# Usta (أسطى) — User Flows

Version 2.0 · 9 December 2026.

## 1. Customer: from search to rating

1. Register (`/register`) or sign in (password or Google). The account is usable at once (no OTP).
2. Home: choose a category, type a name or press "use my location". Results are approved technicians with working hours, nearest first, each marked Available now / Busy now / Outside working hours. The last search and location are kept for 30 minutes.
3. Open a profile: services and prices, photos, stars, cancellations, missed appointments, working hours. No phone number is shown.
4. Send a request: describe the problem, add up to 3 photos, choose "as soon as possible" or a time inside the technician's hours (up to 7 days). Not possible with a negative wallet or an unpaid completed request (BR-19).
5. Chat with the technician. He proposes an appointment and an estimated price; the customer confirms → Scheduled. No answer from the technician in 30 minutes → Expired.
6. The technician arrives and starts → InProgress, then completes with the final price → Completed.
7. Pay: card on Stripe's page (test card 4242 4242 4242 4242), or cash by hand. The request shows as paid when Stripe's webhook arrives or when the technician confirms the cash.
8. Rate 1–5 stars once.

## 2. Technician: from registration to payout

1. Register (`/register/technician`) → Pending, not visible.
2. Fill the profile, location, services, photos and working hours; upload the national ID and certificates.
3. Admin approves → visible in search (BR-04). Rejected → can re-apply after 7 days.
4. Receive a request (bell + email). Answer in the chat or propose an appointment and estimated price within 30 minutes, or reject.
5. Start on arrival (30 minutes late → NoShow, counted on the profile).
6. Complete with the final price.
7. Card payment → wallet + (final price − 10%). Cash → press "I received the money", type the amount → wallet − 10%. A negative wallet hides him from search until he tops up.
8. Withdraw from the wallet to his Stripe Connect Express account.

## 3. Admin

1. Register at `/register/admin` with the admin code, then set up two-factor sign-in (required).
2. Review technicians: open documents, approve / reject / suspend / reactivate.
3. Review profile edits, manage categories and customers.
4. Answer complaints (response + action), review low cash amounts, approve account restores.
5. Every decision is written to `/admin/log`.

## 4. Account

- Forgot password → email link → new password (also ends a lockout).
- Two-factor: scan the QR code, save 10 recovery codes, optionally remember the device for 30 days.
- Delete account with the password → signed out everywhere, hidden, data kept. Signing in again → ask to restore → an Admin accepts.

## 5. Request states

```
Pending ──► Scheduled ──► InProgress ──► Completed
   │            │
   ├─► Rejected └─► NoShow
   └─► Expired
Pending / Scheduled / InProgress ──► Cancelled (customer or technician)
```
