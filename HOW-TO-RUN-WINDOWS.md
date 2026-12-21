# How to run the Secure Student Portal on Windows

This guide takes you from a fresh Windows machine to the application running in a browser. It is written for the
member of the team who has to demo the project, so it also lists the errors we actually hit and how we fixed them.

There are two ways to run it:

* **Way A - SQL Server (LocalDB).** The normal choice for the course, uses EF Core migrations.
* **Way B - SQLite.** No database server at all, one local file. Use this if LocalDB refuses to install.

Total time: about 15 minutes for Way A on a machine that already has the SDKs, 5 minutes for Way B.

---

## 1. What you need

| Tool | Version | Why | Download |
|---|---|---|---|
| .NET SDK | **8.0** (8.0.4xx is fine) | builds and runs the API | https://dotnet.microsoft.com/download/dotnet/8.0 |
| Node.js | **18 LTS or newer** (20 is fine) | builds and runs the React front end | https://nodejs.org |
| SQL Server LocalDB | 2019 or 2022 | the database for Way A | ships with Visual Studio, or install "SQL Server Express LocalDB" separately |
| EF Core CLI tool | 8.x | creates the database from the migrations | `dotnet tool install --global dotnet-ef --version 8.0.11` |

Check the first two from a **new** PowerShell window after installing:

```powershell
dotnet --version      # 8.0.x
node --version        # v18.x or newer
npm --version
```

> If `dotnet --version` prints 6.x or 7.x, install the .NET 8 SDK. The project targets `net8.0` and will not build
> on an older SDK.

---

## 2. Get the project onto the machine

Unzip `Secure-Student-Portal.zip` somewhere **without spaces in the path**, for example `C:\Projects\`.

```
C:\Projects\secure-student-portal\
```

Open PowerShell in that folder:

```powershell
cd C:\Projects\secure-student-portal
```

---

## 3. Way A - SQL Server / LocalDB

### 3.1 Check that LocalDB exists

```powershell
sqllocaldb info
```

You should see at least one instance, usually `MSSQLLocalDB`. If the command is not recognised, LocalDB is not
installed - either install it, or use Way B below.

If the instance exists but is stopped:

```powershell
sqllocaldb start MSSQLLocalDB
```

### 3.2 Check the connection string

Open `backend\appsettings.json`. The default is:

```json
"ConnectionStrings": {
  "SqlServer": "Server=(localdb)\\MSSQLLocalDB;Database=SecureStudentPortal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

That is correct for LocalDB. If you use a full SQL Server instance instead, change `Server=` to something like
`Server=localhost;User Id=sa;Password=YourPassword;` - and remember that a password in this file is a secret, so
keep that file out of git.

### 3.3 Create the database

```powershell
cd backend
dotnet tool install --global dotnet-ef --version 8.0.11   # once per machine, skip if already installed
dotnet restore
dotnet ef database update
```

`dotnet ef database update` runs the migration in `backend\Migrations\` and creates the database with the three
tables. You should see:

```
Applying migration '20261221173418_InitialCreate'.
Done.
```

### 3.4 Set the JWT signing key

The project refuses to start without one. For local work the key is already in
`backend\appsettings.Development.json`, so you can skip this. For anything else:

```powershell
cd backend
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "a-long-random-string-at-least-32-characters"
```

### 3.5 Run the API

```powershell
dotnet run
```

You should see:

```
Now listening on: http://localhost:5080
Application started. Press Ctrl+C to shut down.
```

Leave this window open. The first run also seeds the database (one administrator, six students, their grades) and
creates the AES key file - see section 6.

### 3.6 Run the front end

Open a **second** PowerShell window:

```powershell
cd C:\Projects\secure-student-portal\frontend
npm install
npm run dev
```

You should see:

```
VITE v5.x  ready in 800 ms
➜  Local:   http://localhost:5173/
```

Open **http://localhost:5173** in a browser.

---

## 4. Way B - SQLite, no database server

Use this if LocalDB is not available, or if you want a clean database in two seconds.

```powershell
cd backend
$env:Database__Provider = "Sqlite"
dotnet run
```

The application creates `backend\portal.db`, builds the schema automatically and seeds it. Everything else is the
same: the API listens on port 5080 and the front end on 5173.

To start again from an empty database, stop the API, delete `backend\portal.db`, and run it again.

> The double underscore in `Database__Provider` is how an environment variable sets a nested configuration key
> (`Database:Provider`). In PowerShell, `$env:` variables last only for that window.

---

## 5. One single URL (the way we demo it)

Serving both the pages and the API from port 5080 means one command, one URL, and no second window to explain.

```powershell
cd frontend
npm run build
Remove-Item ..\backend\wwwroot -Recurse -Force -ErrorAction SilentlyContinue
Copy-Item dist ..\backend\wwwroot -Recurse

cd ..\backend
dotnet run
```

Now open **http://localhost:5080**. The API serves the built React application from `wwwroot` and answers
`/api/...` at the same time. You can do this on the presentation laptop and never touch port 5173.

To undo it later, delete `backend\wwwroot` and go back to the two-window setup.

---

## 6. The keys and the passwords (read this once)

Three different secrets exist in this project, and they are handled differently on purpose.

| Secret | Where it lives | What happens if it is lost |
|---|---|---|
| **JWT signing key** | `appsettings.Development.json` (dev only) or user-secrets / `Jwt__Key` | Every existing token becomes invalid. Users sign in again. Nothing is lost. |
| **AES key for the national ID** | `%APPDATA%\SecureStudentPortal\aes.key`, or the environment variable `SSP_AES_KEY` (base64 of 32 bytes) | **The encrypted national IDs cannot be read again.** Copy this file to the team's shared drive. |
| **Passwords** | only as bcrypt hashes in `Users.PasswordHash` | They cannot be "recovered" - that is the point. A user resets the password instead. |

The first time the API starts it creates `aes.key` and writes a warning to the log:

```
warn: SecureStudentPortal.Api.Services.KeyProvider[0]
      No AES key found, so a new one was generated at C:\Users\<you>\AppData\Roaming\SecureStudentPortal\aes.key.
```

To move the key to another machine, either copy that file to the same place, or set the environment variable:

```powershell
# read the current key as base64 and keep it safe
$key = Get-Content "$env:APPDATA\SecureStudentPortal\aes.key"
$env:SSP_AES_KEY = $key

# on the other machine, set the same value before starting the API
```

**The AES key must never be in the database, in the project folder, or in git.** That is the requirement, and it
is also why `.gitignore` excludes `*.key`.

---

## 7. The accounts you can sign in with

The seeder creates these on the first run, only if the `Users` table is empty:

| Role | E-mail | Password |
|---|---|---|
| Administrator | `admin@portal.local` | `Admin@12345` |
| Student (team member) | `antonios.reda@student.local` | `Student@12345` |
| Student | `abanoub.ibrahim@student.local` | `Student@12345` |
| Student | `hussein.taha@student.local` | `Student@12345` |
| Student | `abdelrahman.elsayed@student.local` | `Student@12345` |
| Student | `ahmed.abdelmoneim@student.local` | `Student@12345` |
| Student | `mina.romany@student.local` | `Student@12345` |

You can also register a new student from the Register page; that is the flow the supervisor will probably try.

---

## 8. What to click when you demo it

1. **Login page** - sign in as the administrator.
2. **Dashboard** - search for `Abanoub`; open Edit on one row; add a student; delete it again.
3. **Security demo → Attack input** - the unsafe query returns every student, the safe one returns none.
4. **Security demo → Trigger a server error** - a short message and a reference code. Then open
   `backend\logs\app-<today>.log` and find the same reference with the stack trace.
5. **Security demo → encryption sample** - the stored base64 blob next to the decrypted national ID.
6. **Sign out, register** a new student with a bad e-mail, then a bad password, then a bad student number: three
   different messages, all from the server.
7. **Profile** - change the mobile number and save; try to find any field that lets you change the GPA. There is
   none.
8. **Sign in as a student and open `http://localhost:5080/admin`** - you are sent back to the profile page.

The full checklist with expected results is section 13 of `Secure-Student-Portal-Explained.html`.

---

## 9. Where the log is

```
backend\logs\app-2026-12-21.log
```

One file per day, plain text, one line per event. Errors include the reference code the user saw, so you can
search for it directly:

```powershell
Select-String -Path .\logs\*.log -Pattern "8F3A1C9B" -Context 0,20
```

Every sign-in, failed sign-in, create, update and delete is also logged with the e-mail of the person who did it.

---

## 10. Common problems and their fixes

| Symptom | Cause | Fix |
|---|---|---|
| `You must install or update .NET to run this application` | .NET 8 runtime/SDK missing | install the .NET 8 SDK, then `dotnet --version` |
| `The project file cannot be found` | you are not in the `backend` folder | `cd backend` before `dotnet run` |
| `InvalidOperationException: Jwt:Key is missing or shorter than 32 bytes` | no key in configuration | use `appsettings.Development.json`, or set `Jwt__Key` / user-secrets |
| `A network-related or instance-specific error occurred ... SQL Server` | LocalDB not installed, not started, or wrong server name | `sqllocaldb start MSSQLLocalDB`, or switch to Way B |
| `Cannot open database "SecureStudentPortal" requested by the login` | the migration was never applied | `dotnet ef database update` |
| `dotnet ef` is not recognised | the CLI tool is not installed | `dotnet tool install --global dotnet-ef --version 8.0.11`, then reopen PowerShell |
| `The term 'dotnet-ef' is not recognized` right after installing | the tools folder is not on `PATH` yet | close and reopen PowerShell |
| Port 5080 already in use | another copy of the API is running | close it, or `dotnet run --urls http://localhost:5081` and change the Vite proxy target |
| `npm run dev` says `EADDRINUSE 5173` | another Vite server is running | close it, or `npm run dev -- --port 5174` (and add that port to the CORS list in `Program.cs`) |
| Browser shows `Failed to fetch` / CORS error | the API is not running, or the origin is not allowed | start the API; keep the front end on `localhost:5173` |
| Login always says “Invalid e-mail or password” | you are using a database from a previous run with different seeded passwords | delete the database (or `portal.db`) and run again |
| The profile page shows `Something went wrong on our side` and the log says `CryptographicException` | the AES key file changed or is missing | restore `%APPDATA%\SecureStudentPortal\aes.key`, or reset the database |
| `429 Too Many Requests` on login | the rate limit (10 per minute) was hit during testing | wait a minute |
| The dashboard is empty | you are signed in as a student, or the seeder did not run | sign in as the administrator; check the log for the seeding line |
| `npm install` fails behind a proxy | corporate network | `npm config set proxy http://proxy:port`, or use a phone hotspot |

---

## 11. Resetting everything

**SQL Server (Way A)** - drop the database and re-apply the migration:

```powershell
cd backend
dotnet ef database drop --force
dotnet ef database update
```

**SQLite (Way B)** - stop the API, then:

```powershell
Remove-Item backend\portal.db
```

The next `dotnet run` recreates the schema and reseeds the accounts.

---

## 12. Security settings you should not leave as they are

These are fine for a course demo and not fine for anything real. Say so if you are asked.

| Setting | File | Why it is a demo setting |
|---|---|---|
| `Jwt:Key` in `appsettings.Development.json` | backend | a key in the repository is a key everybody has |
| `Demo:EnableUnsafeEndpoints: true` | `appsettings.Development.json` | the unsafe SQL endpoint exists only to demonstrate the attack |
| HTTP instead of HTTPS | launch settings | a real deployment must use HTTPS |
| Seeded passwords (`Admin@12345`, `Student@12345`) | `Data/DbSeeder.cs` | known passwords, and the seeder runs on every empty database |
| `logs\` folder readable by the current user | backend | on a server, restrict it to the service account |

The unsafe endpoint is switched off by default (`appsettings.json` has `"EnableUnsafeEndpoints": false`), so
publishing the project without the Development settings removes it automatically.

---

## 13. Uninstalling / cleaning up

1. Stop both terminals with `Ctrl+C`.
2. Delete the project folder.
3. Optional: delete the AES key and the log folder
   (`%APPDATA%\SecureStudentPortal\`), and drop the database with `sqllocaldb delete MSSQLLocalDB` - careful, that
   deletes every LocalDB database on the machine, not only this one.
