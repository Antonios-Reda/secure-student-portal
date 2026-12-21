# Secure Student Portal

A small web application for managing student accounts, built for the **Software Security** course project.

Students register, sign in, see their profile and grades and update their contact details. An administrator
searches, adds, edits and deletes student records. The point of the project is not the features: it is the four
security requirements, implemented visibly and explained in `Secure-Student-Portal-Explained.html`.

| Requirement | Where it lives |
|---|---|
| Input validation | `backend/Validation/InputValidator.cs` |
| Error handling | `backend/Middleware/ExceptionHandlingMiddleware.cs` + `backend/Services/FileLoggerProvider.cs` |
| SQL injection prevention | every query is parameterised; demonstration in `backend/Controllers/SecurityDemoController.cs` |
| Cryptography | `backend/Services/EncryptionService.cs` (AES-256-GCM), `backend/Services/PasswordHasher.cs` (bcrypt) |

## What is in this folder

```text
secure-student-portal/
├── Secure-Student-Portal-Explained.html   ← full written explanation (open in a browser)
├── HOW-TO-RUN-WINDOWS.md                  ← setup and run guide for Windows
├── Presentation.html                      ← the slides we show the supervisor (arrow keys)
├── docs/
│   ├── screenshots/                       ← real screenshots of the running app
│   └── build_explanation.py               ← regenerates the explanation from the source code
├── backend/                               ← ASP.NET Core 8 Web API
│   ├── Controllers/                       ← Auth, Profile, Admin, SecurityDemo
│   ├── Data/                              ← AppDbContext, DbSeeder
│   ├── Dtos/                              ← request/response shapes (no entity is bound directly)
│   ├── Middleware/                        ← the exception handler
│   ├── Migrations/                        ← EF Core migrations for SQL Server
│   ├── Models/                            ← User, Student, Grade
│   ├── Services/                          ← encryption, key loading, hashing, JWT, file log
│   ├── Validation/                        ← the input rules
│   └── Program.cs                         ← pipeline, database, seeding
└── frontend/                              ← React 18 + Vite
    └── src/
        ├── pages/                         ← Login, Register, Profile, Admin, SecurityDemo
        ├── components/Layout.jsx
        ├── api.js  auth.jsx  App.jsx  styles.css
```

## Quick start

The short version is below; `HOW-TO-RUN-WINDOWS.md` has the full version with every error message we hit.

1. Install the **.NET 8 SDK** and **Node.js 18+**.
2. Backend:

   ```powershell
   cd backend
   dotnet restore
   dotnet ef database update      # creates the SQL Server database (LocalDB)
   dotnet run                     # http://localhost:5080
   ```

3. Frontend, in a second terminal:

   ```powershell
   cd frontend
   npm install
   npm run dev                    # http://localhost:5173
   ```

4. Sign in with one of the seeded accounts:

   | Role | E-mail | Password |
   |---|---|---|
   | Administrator | `admin@portal.local` | `Admin@12345` |
   | Student | `antonios.reda@student.local` | `Student@12345` |

   The seeder creates the administrator plus the six project members as students, each with grades.

## No SQL Server? Use the SQLite demo database

Set the provider to SQLite and the application creates a local file instead:

```powershell
$env:Database__Provider="Sqlite"
dotnet run
```

The schema is created automatically in this mode (no migrations needed). Delete `portal.db` to start again.

## Security notes for whoever runs this

* `Jwt:Key` must be at least 32 bytes. It is set in `appsettings.Development.json` for local work only;
  for anything else use `dotnet user-secrets` or the environment variable `Jwt__Key`.
* The AES key for the national ID is **not** in the project. It is read from `SSP_AES_KEY` or from
  `%APPDATA%\SecureStudentPortal\aes.key`, and generated on first run. Lose that file and the encrypted
  national IDs cannot be read again.
* The demonstration endpoint that runs an unsafe SQL query is disabled unless
  `Demo:EnableUnsafeEndpoints` is `true`, and it is `true` only in `appsettings.Development.json`.
  Run it on a local test database, never on real data.
* The demo runs on HTTP. A real deployment needs HTTPS.

## The team

Antonios Reda · Abanoub Ibrahim · Hussein Taha · Abdelrahman El-Sayed · Ahmed Abdelmoneim · Mina Romany
