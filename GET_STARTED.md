# GET STARTED — JwtAuthApiTask

Quick steps to onboard and run this project

Prerequisites
- .NET 9 SDK (dotnet --version should report 9.x, e.g. 9.0.100)
- (optional) dotnet-ef for CLI migrations:
  ```bash
  dotnet tool install --global dotnet-ef --version 9.0.0
  ```

Clone / open
```bash
# from your machine
git clone <repo-url>
cd JwtAuthApiTask/JwtAuthApiTask
# or open the folder in VS Code
code .
```

Configuration
- The repo includes an example appsettings.json at:
  <dir>/JwtAuthApiTask/JwtAuthApiTask/appsettings.json
- Default connection: SQLite file `auth.db` (in project folder).
- Default JwtSettings are present. To generate a stronger secret:
  ```bash
  openssl rand -base64 32
  ```
  Replace `JwtSettings:Secret` in appsettings.json or add an `appsettings.Development.json`.

Restore, build, and run
```bash
cd > /JwtAuthApiTask

# restore & build
dotnet restore
dotnet build

# optional: apply EF migrations from CLI (Program.cs calls Migrate() on startup anyway)
dotnet ef database update

# run (enable Development to see Swagger UI)
export ASPNETCORE_ENVIRONMENT=Development
dotnet run
```

What to expect
- The app will create / update the SQLite DB file `auth.db`.
- In Development environment Swagger UI is available (console shows the exact URLs), typically:
  https://localhost:5001/swagger

Notes / troubleshooting
- If you see build errors about Microsoft.OpenApi / Swashbuckle: ensure project package versions are compatible (Swashbuckle.AspNetCore 10.x requires Microsoft.OpenApi >= 2.3.0). Run:
  ```bash
  dotnet restore
  dotnet build
  ```
- Program.cs already calls `db.Database.Migrate()` on startup so CLI migrations are optional.
- If ports differ, check the console output or set `ASPNETCORE_URLS` before `dotnet run`.
