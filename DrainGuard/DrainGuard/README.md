# DrainGuard BD - Smart Drain Monitoring & Waterlogging Management System

**Project Name:** `DrainGuard`  
**Database Name:** `DrainGuardDb`  
**Framework:** ASP.NET Core MVC (.NET 9, C#) + Entity Framework Core + SQL Server + ASP.NET Core Identity

## Implemented Modules

- **4 Role-Based Dashboards & Authorization:**
  - **Citizen** (`citizen@drainguard.bd` / `Citizen123!`): Register/login, submit GPS + multi-photo waterlogging reports, view nearby reports, track report status & notifications.
  - **City Corporation Administrator** (`admin@drainguard.bd` / `Admin123!`): Priority-ranked queue, filter by area/date/severity/status, duplicate grouping, verify reports, override priority inputs with audit log, assign tasks to cleaning teams, manage teams.
  - **Cleaning Team / Field Worker** (`cleaner@drainguard.bd` / `Cleaner123!`): View assigned tasks, navigate via Google Maps link, update status, upload Before/After/Evidence photos, report blockers.
  - **Supervisor** (`supervisor@drainguard.bd` / `Supervisor123!`): Monitor team workload, review before/after evidence, approve/reject/escalate tasks, view overdue & completed tasks.
- **Weighted Priority Scoring Engine (`PriorityService`):**
  - `0.30 * WaterDepth + 0.25 * RoadAccessibility + 0.15 * VerifiedReports + 0.15 * Duration + 0.15 * LocationImportance` (normalized 0–100, categories: Critical 80–100, High 60–79, Medium 40–59, Low 0–39).
- **Dhaka Interactive Map (`MapController` + `dhaka-map.js`):**
  - Supports **Google Maps JavaScript API** when `GoogleMaps:ApiKey` is configured, and falls back to **Leaflet + OpenStreetMap** out of the box when no API key is configured.
  - Pilot areas seeded: **Mirpur, Mohammadpur, Dhanmondi, Uttara** (all seeded records are clearly tagged `Sample Data`).
- **Bilingual UI Toggle:** English / বাংলা navbar switch.

## Running Locally

1. Ensure SQL Server LocalDB (or update `ConnectionStrings:DrainGuardDb` in `appsettings.json`, e.g. to `Server=localhost\SQL2025;Database=DrainGuardDb;...`).
   Reference schema is also included in `Database/DrainGuardDb.sql`.
2. Optionally set a restricted Google Maps JavaScript API key using User Secrets (do not commit unrestricted keys):
   ```powershell
   dotnet user-secrets init
   dotnet user-secrets set "GoogleMaps:ApiKey" "YOUR_RESTRICTED_KEY"
   ```
3. Run the application:
   ```powershell
   dotnet run --project DrainGuard.csproj
   ```
   On startup, `DbInitializer` creates `DrainGuardDb`, Identity roles, pilot areas, drains, teams, and clearly labeled sample reports/tasks.
