# Usta (أسطى) — UI / UX

Version 2.0 · 9 December 2026 · rebrand from Taska to Usta (team decision, December 2026).

## Brand

- Name shown to users: **Usta / أسطى** (resx key `Usta`). Code names (solution, projects, namespaces, `taska_theme`, the `taska:two_factor` claim, migrations) keep the old name on purpose.
- Logo: the "H" idea, every letter is a tool: U = sink-trap pipe, S = cable with a plug, T = hammer, A = ladder.
- Files in `TechnicianPlatform/wwwroot/images`: `usta-logo.svg`, `usta-logo-white.svg`, `usta-mark.svg` (app icon), PNG copies (`usta-logo-navy.png`, `usta-logo-white.png`, `usta-mark-180.png`, `usta-mark-512.png`) and `favicon.ico`.
- The tape-measure strip (`.tk-tape`) is the only decoration.

## Design tokens (`wwwroot/css/site.css`)

| Token | Light | Dark |
| --- | --- | --- |
| `--primary` (interactive color) | `#1D2B44` navy | `#FFC400` yellow |
| `--primary-light` | `#2C3F60` | `#FFD23F` |
| `--primary-dark` | `#131D2F` | `#F5A800` |
| `--accent` | `#FFC400` yellow | `#FFC400` |
| `--accent-hover` | `#FFD23F` | |
| `--bg` | `#F5F7FA` | `#0E1522` |
| `--surface` | `#FFFFFF` | dark navy |
| `--text` | `#131D2F` | light |
| `--text-muted` | `#56637A` | |

- Main buttons: yellow background with navy text. In dark mode the interactive color is yellow.
- Font: **Alexandria** (Arabic and Latin), stored locally in `wwwroot/lib/alexandria`.
- Icons: lucide (local). Bootstrap 5.1 for the grid and components. No CDN.
- Theme: light / dark switch in the header, kept in `localStorage` (`taska_theme`).
- Language: Arabic (RTL) / English switch in the header, kept in a cookie. Numbers and dates use the English format in both languages; dates are shown in Egypt time.

## Layout

- Header: logo, role menu, notifications bell with unread count (refreshed every 30 seconds), language and theme switches, user menu (profile, two-factor, wallet, delete account, logout).
- Lists: page size 10, pager with previous / next arrows only.
- Forms: one ViewModel per form; errors shown under each field in the same format everywhere; validation runs in the browser and on the server.
- Empty results show the same page with a message, never an error page.

## Screens by role

| Role | Screens |
| --- | --- |
| Guest | Welcome, login, register (customer / technician / admin with code), forgot / reset password, login with 2FA or recovery code, Google sign-in completion |
| Customer | Home (search by category, name, location, "available now"), technician profile, new request, my requests, request details (chat, proposal, payment, rating), wallet, complaints, notifications, two-factor settings |
| Technician | Account status, profile edit (data, services, photos, working hours, documents), jobs list, request details (chat, propose appointment, start, complete, confirm cash), wallet, complaints, notifications |
| Admin | Dashboard (statistics), technicians review, edit requests, categories, customers, requests, payments, cash reviews, technician payments, reviews, complaints, restore requests, decisions log |

## Request details screen

The center of the product. It shows the status, the customer's problem and photos, the location link (opens Google Maps), the chat (refreshed every 4 seconds), and the actions allowed for the viewer and the current status:

| Status | Customer | Technician |
| --- | --- | --- |
| Pending | Chat, confirm proposal, cancel | Chat, propose appointment + estimated price, reject, cancel |
| Scheduled | Chat, cancel | Start (on arrival), cancel |
| InProgress | Chat, cancel | Complete with final price, cancel |
| Completed | Pay (card or cash), rate | Confirm cash received |
| Rejected / Cancelled / Expired / NoShow | Read-only chat | Read-only chat |
