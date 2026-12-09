# Usta (أسطى) — Master Documentation Index

Version 2.0 · 9 December 2026 · replaces the Taska documentation set.

| # | Deliverable | Files |
| --- | --- | --- |
| 1 | Repository and technical documentation | [Repository/Repository-Documentation.md](Repository/Repository-Documentation.md) |
| 2 | Project management (Scrum / Kanban) | [Project-Management/PROJECT-MANAGEMENT.md](Project-Management/PROJECT-MANAGEMENT.md), [backlog](Project-Management/Trello-Jira-Backlog.md), [tasks.csv](Project-Management/tasks.csv), [Jira](Project-Management/Jira/), [Trello](Project-Management/Trello/), [dashboard](Project-Management/USTA-Project-Dashboard.html) |
| 3 | Software Requirements Specification (MVP) | [SRS/Usta-SRS-MVP.md](SRS/Usta-SRS-MVP.md), [PDF](SRS/Usta-SRS-MVP.pdf) |
| 4 | Classes specifications | [Classes/Usta-Classes-Specifications.md](Classes/Usta-Classes-Specifications.md), [PDF](Classes/Usta-Classes-Specifications.pdf) |
| 5 | UI / UX design | [UI-UX/UI-UX.md](UI-UX/UI-UX.md), [Sitemap](UI-UX/Sitemap.md), [User flows](UI-UX/User-Flows.md) |
| 6 | Team rules and decisions | [AGENTS.md](AGENTS.md) |

## Summary

- Product: Usta / أسطى, a platform that connects customers with verified technicians near them (was Taska).
- Stack: ASP.NET Core MVC on .NET 8, SQL Server, EF Core 8 Code First, Identity, Stripe (test mode), N-Tier.
- Roles: Customer, Technician, Admin.
- Quality: 103 xUnit tests, CI on every push and pull request, CD to MonsterASP.NET after CI passes on `main`.
- Status: MVP features done; deployment to free hosting in progress; saved addresses postponed.
