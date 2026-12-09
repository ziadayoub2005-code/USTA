# Usta (أسطى) — Classes Specifications

Version 2.0 · 9 December 2026 · taken from the code in `TechnicianPlatform.DAL` (Entities, Enums, Configurations). Replaces the Taska version of 10 November 2026.

Every entity has `Id` (int, primary key) and `CreatedAt` (DateTime, UTC) from `BaseEntity`, except `User`, which extends `IdentityUser<int>` and has its own `CreatedAt`. Mapping is Fluent API, one configuration class per entity. Dates are stored in UTC and shown in Egypt time. Collections are `ICollection<T>`.

## Enums

| Enum | Values |
| --- | --- |
| UserRole (Identity roles, Ids 1–3) | Customer, Technician, Admin |
| ApprovalStatus | Pending, Approved, Rejected, Suspended |
| EditRequestStatus | Pending, Approved, Rejected |
| DocumentType | NationalId, Certificate |
| RequestStatus | Pending, Scheduled, InProgress, Completed, Rejected, Cancelled, Expired, NoShow |
| PaymentMethod | Cash, Card |
| ComplaintStatus | Open, Closed |
| WalletEntryType (stored as text) | CardEarning, CashCommission, TopUp, Withdrawal |
| AdminActionType | ApproveTechnician, RejectTechnician, SuspendTechnician, ReactivateTechnician, DeactivateUser, ReactivateUser, ApproveEditRequest, RejectEditRequest, RespondComplaint, SaveCategory, RestoreAccount, ReviewCashPayment |

## User (extends IdentityUser<int>)

Serves FR-01–07, FR-44–48. Email, phone, password hash, lockout and 2FA data come from Identity.

| Attribute | Type | Rules |
| --- | --- | --- |
| FullName | string | Required, max 150 |
| PhoneNumber | string | Required, max 20, unique |
| Email | string | Required, unique (normalized) |
| IsActive | bool | Default true; false = deactivated by an Admin |
| IsDeleted, DeletedAt | bool, DateTime? | Account closed by its owner; data is kept |
| RestoreRequestedAt | DateTime? | Set when a deleted user asks to come back |
| StripeAccountId | string? | Stripe Connect (Express) account for withdrawals |

Relationships: one TechnicianProfile (optional); many ServiceRequests as customer, Reviews, Complaints (submitted and handled), ChatMessages (sent and received), Notifications, WalletEntries.

## ServiceCategory

FR-18, FR-36. `Name` required, max 100, unique; `Description` max 500; `IsActive` default true. Seeded: Electricity, Plumbing, Air Conditioning, Gas, Carpentry. Has many TechnicianProfiles and ProfileEditRequests.

## TechnicianProfile

FR-02, FR-08–17, BR-03–09, BR-13.

| Attribute | Type | Rules |
| --- | --- | --- |
| UserId | int | FK User, unique (one profile per user) |
| CategoryId | int | FK ServiceCategory; exactly one specialty (BR-05) |
| DisplayName | string | Required, max 150 |
| Bio | string? | Max 1000 |
| WorkArea | string | Required, max 200 |
| Latitude, Longitude | double? | Optional; without them the technician is not in location search |
| ContactPhone | string | Required, max 20; never shown to customers |
| ApprovalStatus | ApprovalStatus | Default Pending |
| ReviewedAt | DateTime? | Time of the last Admin decision (BR-09) |
| CancellationsCount | int | Cancellations after Pending (BR-13) |
| NoShowCount | int | Missed appointments (BR-13) |

Has many ProfileEditRequests, TechnicianDocuments, TechnicianServices, PortfolioPhotos, WorkingHours, ServiceRequests, Reviews.

## ProfileEditRequest

FR-16, BR-08. Proposed basic data only: `CategoryId`, `DisplayName` (150), `Bio` (1000), `WorkArea` (200), `Latitude`, `Longitude`, `ContactPhone` (20); `Status` EditRequestStatus (default Pending); `ReviewedAt`.

## TechnicianDocument

FR-13, BR-07. `DocumentType` (NationalId or Certificate), `FilePath` (required, max 500). Saved in `App_Data/documents`, opened only by the owner and Admins.

## TechnicianService

FR-10. `Name` required, max 150; `Price` decimal. No review needed.

## PortfolioPhoto

FR-11. `FilePath` required, max 500 (`App_Data/portfolio`, jpg/png/webp, 1 MB, shown only to the technician, Admins and his customers).

## WorkingHour

FR-12, BR-04. `DayOfWeek`, `IsDayOff`, `StartTime`, `EndTime` (TimeOnly?). One row per technician per day (unique index).

## ServiceRequest

FR-21–30, FR-43, FR-49, BR-11–13, BR-19.

| Attribute | Type | Rules |
| --- | --- | --- |
| CustomerId, TechnicianProfileId | int | FKs |
| Description | string | Required, max 2000 |
| Status | RequestStatus | Default Pending; moves only as BR-11 |
| Latitude, Longitude | double | Customer's browser location |
| PreferredAt | DateTime? | Null = as soon as possible |
| ProposedAt, EstimatedPrice | DateTime?, decimal? | Technician's proposal in the chat |
| ScheduledAt | DateTime? | Confirmed appointment |
| TechnicianRespondedAt | DateTime? | First answer; stops the 30-minute expiry |
| FinalPrice | decimal? | Recorded at completion; the payment amount |
| CashRequestedAt | DateTime? | Customer chose cash |
| CancelledByUserId, CancellationReason | int?, string? | Reason max 500 |

Has one Review, one Payment; many Complaints, ChatMessages, RequestPhotos (up to 3, `App_Data/request-photos`).

## Review

FR-24, BR-14. `ServiceRequestId` (unique), `CustomerId`, `TechnicianProfileId`, `Stars` 1–5, `Comment` max 1000.

## Payment

FR-43, FR-53–54, BR-18.

| Attribute | Type | Rules |
| --- | --- | --- |
| ServiceRequestId | int | Unique: one payment per request |
| Method | PaymentMethod | Cash or Card |
| Amount | decimal | Final price (card) or amount received (cash) |
| TechnicianCommission | decimal | 10%, rounded to the piaster |
| NeedsReview, ReviewedAt | bool, DateTime? | Cash below the estimated or final price |
| PaidAt | DateTime | |
| StripeSessionId | string? | Max 255, unique when set; saved only from the signed webhook |

## WalletEntry

FR-55–56, BR-19. `UserId`, `Amount` (+/−), `Type` WalletEntryType, `ServiceRequestId?`, `StripeReference` (max 255, unique when set). Balance = sum of the user's rows.

## Complaint

FR-25, FR-31, FR-40, BR-15–16. `SubmittedByUserId`, `ServiceRequestId?` (must be the complainer's request), `Subject` (200), `Details` (2000), `Status` (Open/Closed), `AdminResponse` (2000), `ActionTaken` (500), `HandledByAdminId?`.

## ChatMessage

FR-32, BR-17. `SenderId`, `ReceiverId`, `ServiceRequestId`, `Body` (required, max 2000).

## Notification

FR-50. `UserId`, `MessageKey` (resx key, max 300), `ServiceRequestId?`, `Url` (max 300), `IsRead`. Index on (UserId, IsRead).

## RequestPhoto

FR-21. `ServiceRequestId`, `FilePath`.

## AdminActionLog

FR-51. `AdminId?`, `AdminName` (150), `Action` AdminActionType, `TargetName` (200), `TargetId`, `Note` (1000). Written in the same save as the decision; read only.
