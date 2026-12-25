# State Security Projects

An ASP.NET Core MVC application for managing attendance records and vehicle movements. The application uses MySQL for persistence and provides authenticated, role-aware record workflows.

## Features

- Attendance record entry, search, details, and pagination
- Vehicle entrance and exit records, search, details, and pagination
- Database-backed combo boxes with automatic field fill
- Admin-created user accounts and BCrypt password hashing
- Session authentication, anti-forgery checks, and login rate limiting
- Production security headers and HTTPS Strict Transport Security

## Technology

- ASP.NET Core MVC, targeting .NET 9
- Entity Framework Core with Pomelo's MySQL provider
- MySQL 8 or compatible server
- Bootstrap, jQuery, and unobtrusive validation assets served locally

Pinned NuGet package versions are in [`packages-versions.txt`](packages-versions.txt). It includes direct and transitive packages from the current restore.

## Access model

All signed-in accounts can browse the shared records and use the shared combo-box data. New accounts created by an administrator receive the `user` role.

| Role | Add records | Edit records | Delete records | Create accounts |
| --- | --- | --- | --- | --- |
| `admin` | Yes | Yes | Yes | Yes |
| `secretary` | Yes | Yes | No | No |
| `user` | Yes | No | No | No |

The role checks are enforced by the server. Hiding a button in a view is not the access-control mechanism.

## Local setup

### Requirements

- .NET 9 SDK
- MySQL 8 or a compatible MySQL service

### Configure the database

1. Create the `dawame_db` and `movement_cars` databases and load the application tables from [`schema.sql`](schema.sql).
2. Ensure `dawame_db.users` exists. The application expects `Id`, `Username`, `PasswordHash`, `Role`, and `CreatedAt` columns. If it does not exist, create it with:

   ```sql
   CREATE TABLE IF NOT EXISTS dawame_db.users (
       Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
       Username VARCHAR(50) NOT NULL UNIQUE,
       PasswordHash VARCHAR(255) NOT NULL,
       Role VARCHAR(20) NOT NULL DEFAULT 'user',
       CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
   ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
   ```

3. Provision the first administrator in `dawame_db.users` with a BCrypt password hash. Public registration is disabled; an administrator creates subsequent accounts from the application.

### Configure local connection strings

Copy [`.env.example`](.env.example) to `.env`, then replace the placeholders with your database connection details:

```env
ConnectionStrings__DefaultConnection=Server=<mysql_host>;Port=<mysql_port>;Database=dawame_db;User=<db_user>;Password=<db_password>;CharSet=utf8mb4;
ConnectionStrings__MovementCarsConnection=Server=<mysql_host>;Port=<mysql_port>;Database=movement_cars;User=<db_user>;Password=<db_password>;CharSet=utf8mb4;
```

Use `127.0.0.1:3306` for a local MySQL server. To connect to a hosted database from your machine, use the host and port provided by that service. The app loads `.env` only in Development. The real `.env` file is excluded from Git and Docker build contexts; do not commit it.

### Run the application

From the repository root:

```powershell
dotnet restore StateSecurityProjects/StateSecurityProjects.csproj
dotnet run --project StateSecurityProjects/StateSecurityProjects.csproj --launch-profile http
```

The HTTP launch profile uses `http://localhost:5026`. The HTTPS profile is also available in `Properties/launchSettings.json`.

## Production configuration

The Docker image runs with `ASPNETCORE_ENVIRONMENT=Production`. Configure these variables in the hosting service's secret/environment settings:

- `ConnectionStrings__DefaultConnection`
- `ConnectionStrings__MovementCarsConnection`

For production, use a database account with only the permissions the application needs. Do not place production credentials in `appsettings.json`, `.env`, source code, or a public issue. The application does not load `.env` in Production.

The repository includes a Dockerfile and `railway.json` for Railway deployment. Configure both connection-string variables on the app service before starting the deployment.

## Security notes

- Passwords are stored as BCrypt hashes.
- Sessions use HttpOnly and SameSite cookies with a 30-minute idle timeout; production cookies are marked Secure.
- Login attempts are limited to five per minute per remote IP.
- State-changing form posts validate anti-forgery tokens; logout uses POST.
- Security headers include a Content Security Policy, frame protection, MIME-sniffing protection, referrer policy, and permissions policy.
- The app serves its own static assets and does not configure cross-origin access.

## Project layout

```text
StateSecurityProjects/
  Controllers/   MVC actions and access checks
  Data/          Entity Framework Core contexts
  Models/        Database entities and account view models
  Views/         Razor pages
  wwwroot/       CSS, JavaScript, images, and local vendor assets
schema.sql       MySQL schema and rank seed data
Dockerfile       Production container build
railway.json     Railway deployment configuration
```
