# Gym management system

Multi-gym app. .NET 8 API + SQL Server (EF Core) in `GymManagementSystem/`; the built Angular app is served from its `wwwroot/` (Angular source is not in this folder).

## Layout
- `Controllers/` thin; `Services/` load and save; `Rules/` business rules (no database)
- `DTOs/` request shapes; `Entities/` EF model and responses
- Gym data is filtered by gym in `ApplicationDbContext` query filters, not in each query
- Broken rule: throw `RuleException` / `ForbiddenException`
- Every response: `{ success, message, data }` (paged lists add `total`)

## Roles
- Platform admin: password only (`PlatformAdmin:Password`); manages gyms and their subscriptions
- Owner and staff: log in with gym short name, username, password
- A gym without a running subscription gets 403

## Product decisions
- Joining fee is charged as sent; `null` = none; none on renewal; staff may only send the plan's fee
- Dues: `GET /api/payment/summary`. Overdue = unpaid balance of a started membership, or lapsed up to 90 days (`Rules/Dues.cs`). Totals are owner-only
- Attendance API is commented out on purpose
- "Today" is India time; stored timestamps are UTC
- Automatic reminders: `GymTenants.ReminderDays` (set by the owner, empty = off), sent by `Services/AutoReminders.cs` between 10:00 and 20:00 India time while the app is awake
- Freeze (owner): extends the membership's end and moves later ones by the same days (`Rules/Freeze.cs`); `FrozenDays` is already inside the end date
- Member photos: `Uploads/members/`, database keeps only the file name
- Reminders are SMS through textbee (`ISmsSender`); key in `Sms:ApiKey` (user-secrets in dev, never committed). Welcome, payment receipt and reminder texts are in `Services/MemberSms.cs`; override with `Sms:WelcomeTemplate`, `Sms:ReceiptTemplate`, `Sms:DueTemplate`, `Sms:ReminderTemplate`, `Sms:ExpiredTemplate` (placeholders `{name}`, `{gym}`, `{start}`, `{end}`, `{amount}`, `{paid}`, `{balance}`; reminders also `{first}`, `{when}`)

## Commands
- Run: `dotnet run --launch-profile https` (https://localhost:7189)
- Test: stop the running API first (it locks the build), then `dotnet test GymManagementSystem.Tests`
- Local admin password: `dotnet user-secrets set "PlatformAdmin:Password" "..."`

## Deploy (MonsterASP, https://gymmaster.doasp.net)
- `ng build`, copy `dist/<app>/browser/*` into `wwwroot/`, publish with Web Deploy
- Keep "Remove additional files at destination" off, or photos are deleted
- Live settings: `appsettings.Production.json` (git-ignored)
- Schema change: add an EF migration; the API applies pending ones when it starts. Back up the hosted database first

Never commit passwords, keys or connection strings.
