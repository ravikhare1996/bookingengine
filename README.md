# bookingengine

ALNASA unified travel booking portal and backend, built with ASP.NET Core MVC (.NET 8), Razor views and SQL Server.

## Source layout

- `ALNASA.PORTAL/ALNASA.PORTAL.UI`: customer frontend, agent/admin screens and unified application host.
- `ALNASA.PORTAL/ALNASA.PORTAL.BLL`: business logic.
- `ALNASA.PORTAL/ALNASA.PORTAL.DAL`: SQL Server data access.
- `ALNASA.PORTAL/ALNASA.PORTAL.BOL`: application models.
- `ALNASA.PORTAL/ALNASA.PORTAL.Common`: shared utilities and configuration.
- `HotelFlight/WebApi`: hotel/flight API controllers, booking services, repositories and PDF generation.
- `HotelFlight/TBOFlight`, `HotelFlight/TBOHotel`: supplier integrations.
- `ALNASA.PORTAL/net8`: parallel migration source tree; confirm the intended project before editing or publishing.

## Local setup

Install the .NET 8 SDK and configure access to the required SQL Server databases and supplier accounts. Environment configuration, credentials, runtime data and build output are deliberately excluded from Git.

Use the `appsettings.example.json` files beside the application projects as configuration shape references. Copy the appropriate example to `appsettings.Local.json` and provide your own values. Set `ASPNETCORE_ENVIRONMENT=Development` for local development. Database schema and supplier setup must be provisioned separately; SQL scripts are under `HotelFlight/WebApi/Database`.

```powershell
dotnet restore ALNASA.PORTAL/ALNASA.PORTAL.sln
dotnet build ALNASA.PORTAL/ALNASA.PORTAL.sln
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project ALNASA.PORTAL/ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj
```

The unified host redirects `/` to `/B2C/Home` and exposes `/health`.

## Sync changes to GitHub

```powershell
git status
git add .
git commit -m "Describe your changes"
git push -u origin main
```

Review staged changes before committing. Keep local credentials and customer/supplier runtime captures outside version control.
