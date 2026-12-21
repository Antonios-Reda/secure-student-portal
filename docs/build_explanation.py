#!/usr/bin/env python3
"""Builds 'Secure-Student-Portal-Explained.html' from the real source files.

Every code block in the document is read from the project at build time, so the
document can never drift from the code that is actually shipped.
Run:  python3 docs/build_explanation.py
"""
from pathlib import Path
import html

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "Secure-Student-Portal-Explained.html"


def read(path: str) -> str:
    return (ROOT / path).read_text(encoding="utf-8")


def between(text: str, start: str, end: str | None = None) -> str:
    i = text.index(start)
    j = text.index(end, i) if end else len(text)
    return text[i:j].strip("\n")


def code(path: str, start: str | None = None, end: str | None = None, note: str = "") -> str:
    text = read(path)
    body = between(text, start, end) if start else text.strip("\n")
    label = f'<div class="code-label">{html.escape(path)}</div>' if not note else f'<div class="code-label">{html.escape(note)}</div>'
    return f'<div class="code">{label}<pre><code>{html.escape(body)}</code></pre></div>'


CSS = """
:root{
  --ink:#101828; --soft:#344054; --muted:#667085; --line:#e4e7ec;
  --primary:#4338ca; --primary-soft:#eef2ff; --bg:#ffffff; --panel:#f9fafb;
  --danger:#b42318; --danger-soft:#fef3f2; --ok:#047857; --ok-soft:#ecfdf5;
  --code-bg:#0f172a; --code-ink:#e2e8f0;
}
*{box-sizing:border-box}
body{margin:0;font-family:"Segoe UI",system-ui,-apple-system,Arial,sans-serif;color:var(--ink);
     background:var(--bg);line-height:1.65;font-size:16px}
.wrap{max-width:900px;margin:0 auto;padding:0 28px 90px}
header.cover{background:linear-gradient(140deg,#0b1120,#1e1b4b 55%,#312e81);color:#fff;
     padding:64px 0 52px;margin-bottom:44px}
header.cover .wrap{padding-bottom:0}
.eyebrow{text-transform:uppercase;letter-spacing:.12em;font-size:12px;font-weight:700;color:#a5b4fc;margin:0 0 14px}
h1{font-size:40px;line-height:1.15;margin:0 0 16px;letter-spacing:-.02em}
header.cover p{color:#cbd5e1;font-size:17px;max-width:640px;margin:0 0 26px}
.meta{display:flex;gap:10px;flex-wrap:wrap}
.meta span{background:rgba(255,255,255,.1);border:1px solid rgba(255,255,255,.18);border-radius:999px;
     padding:6px 14px;font-size:13px;color:#e0e7ff}
h2{font-size:27px;margin:56px 0 14px;letter-spacing:-.01em;padding-top:10px;border-top:1px solid var(--line)}
h3{font-size:19px;margin:32px 0 10px}
h4{font-size:16px;margin:22px 0 8px;color:var(--soft)}
p{margin:0 0 14px}
ul,ol{margin:0 0 16px;padding-left:22px}
li{margin:5px 0}
code{font-family:"Cascadia Code",Consolas,monospace;font-size:13.5px;background:#f2f4f7;
     padding:1px 5px;border-radius:4px}
a{color:var(--primary)}
.toc{background:var(--panel);border:1px solid var(--line);border-radius:14px;padding:22px 26px;margin:0 0 12px}
.toc h3{margin:0 0 10px}
.toc ol{columns:2;column-gap:32px;margin:0;padding-left:20px;font-size:14.5px}
.toc a{text-decoration:none}
.code{background:var(--code-bg);border-radius:12px;margin:14px 0 20px;overflow:hidden}
.code-label{background:rgba(255,255,255,.06);color:#a5b4fc;font-size:11.5px;letter-spacing:.05em;
     padding:8px 16px;font-family:"Cascadia Code",Consolas,monospace;border-bottom:1px solid rgba(255,255,255,.08)}
.code pre{margin:0;padding:16px 18px;overflow-x:auto}
.code code{background:none;color:var(--code-ink);padding:0;font-size:13px;line-height:1.6;white-space:pre}
table{width:100%;border-collapse:collapse;margin:14px 0 22px;font-size:14.5px}
th{text-align:left;background:var(--panel);font-size:12px;text-transform:uppercase;letter-spacing:.06em;
   color:var(--muted);padding:10px 12px;border-bottom:2px solid var(--line)}
td{padding:10px 12px;border-bottom:1px solid var(--line);vertical-align:top}
tbody tr:hover{background:#fcfcfd}
.callout{border-left:4px solid var(--primary);background:var(--primary-soft);border-radius:0 10px 10px 0;
     padding:14px 18px;margin:18px 0}
.callout.warn{border-color:#dc6803;background:#fffaeb}
.callout.danger{border-color:var(--danger);background:var(--danger-soft)}
.callout.ok{border-color:var(--ok);background:var(--ok-soft)}
.callout p:last-child{margin-bottom:0}
.callout strong{display:block;margin-bottom:4px;font-size:14px;text-transform:uppercase;letter-spacing:.05em}
figure{margin:22px 0 26px}
figure img{width:100%;border:1px solid var(--line);border-radius:12px;box-shadow:0 14px 34px -22px rgba(16,24,40,.6)}
figcaption{font-size:13.5px;color:var(--muted);margin-top:8px;text-align:center}
.arch{display:grid;grid-template-columns:1fr 1fr 1fr;gap:14px;margin:20px 0 26px}
.arch .box{background:var(--panel);border:1px solid var(--line);border-radius:12px;padding:16px}
.arch .box h4{margin:0 0 8px;font-size:13px;text-transform:uppercase;letter-spacing:.06em;color:var(--muted)}
.arch .box ul{margin:0;padding-left:18px;font-size:14px}
.pillrow{display:flex;gap:8px;flex-wrap:wrap;margin:10px 0 18px}
.pillrow span{background:var(--primary-soft);color:var(--primary);border:1px solid #c7d2fe;
     border-radius:999px;padding:4px 12px;font-size:13px;font-weight:600}
.steps{counter-reset:step;list-style:none;padding:0}
.steps>li{counter-increment:step;position:relative;padding:0 0 0 46px;margin:0 0 18px}
.steps>li::before{content:counter(step);position:absolute;left:0;top:0;width:30px;height:30px;
     border-radius:50%;background:var(--primary);color:#fff;display:grid;place-items:center;
     font-size:14px;font-weight:700}
footer{margin-top:60px;padding-top:22px;border-top:1px solid var(--line);color:var(--muted);font-size:13.5px}
@media print{.code{break-inside:avoid}figure{break-inside:avoid}header.cover{background:#1e1b4b!important;-webkit-print-color-adjust:exact}}
@media (max-width:760px){.arch{grid-template-columns:1fr}.toc ol{columns:1}h1{font-size:30px}}
"""


def section_toc():
    return """
    <div class="toc">
      <h3>What is inside this document</h3>
      <ol>
        <li><a href="#idea">The idea of the project</a></li>
        <li><a href="#team">The team and who does what</a></li>
        <li><a href="#architecture">Architecture</a></li>
        <li><a href="#database">The database</a></li>
        <li><a href="#screens">The screens, one by one</a></li>
        <li><a href="#api">The API, endpoint by endpoint</a></li>
        <li><a href="#validation">Security requirement 1: input validation</a></li>
        <li><a href="#errors">Security requirement 2: error handling</a></li>
        <li><a href="#sqli">Security requirement 3: SQL injection</a></li>
        <li><a href="#crypto">Security requirement 4: cryptography</a></li>
        <li><a href="#extra">Four extra protections we added</a></li>
        <li><a href="#lifecycle">One login request, step by step</a></li>
        <li><a href="#testing">How to test everything in ten minutes</a></li>
        <li><a href="#limits">Limitations and what we would add next</a></li>
        <li><a href="#glossary">Small glossary</a></li>
      </ol>
    </div>
    """


def build() -> str:
    parts = []
    parts.append("""<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Secure Student Portal - full explanation</title>
<style>""" + CSS + """</style>
</head>
<body>
<header class="cover">
  <div class="wrap">
    <p class="eyebrow">Software Security · Course Project</p>
    <h1>Secure Student Portal</h1>
    <p>A complete, honest explanation of a small web application built to show four security ideas at work:
       input validation, safe error handling, protection from SQL injection, and cryptography.</p>
    <div class="meta">
      <span>React 18 + Vite</span>
      <span>ASP.NET Core 8 Web API</span>
      <span>Entity Framework Core</span>
      <span>SQL Server / SQLite</span>
      <span>AES-256-GCM + bcrypt</span>
    </div>
  </div>
</header>
<div class="wrap">
""")

    parts.append(section_toc())

    # ---------------------------------------------------------------- 1
    parts.append(f"""
<h2 id="idea">1. The idea of the project</h2>

<p>The portal manages student accounts: a student can register, sign in, look at his own profile and grades and
change a couple of allowed fields. An administrator can search the students, add a new one, edit a record and
delete it. That is the whole functional side, and it is deliberately small.</p>

<p>The real subject of the project is the second half of the sentence: <em>the same small application, written
so that the four security requirements of the course are visibly satisfied</em>.</p>

<table>
  <thead><tr><th>Requirement</th><th>What the project does about it</th><th>Where to look</th></tr></thead>
  <tbody>
    <tr><td>A. Input validation</td><td>Every value is checked on the server against a rule: e-mail format, password
        strength, student-number format, 14-digit national ID, phone format, required fields. The browser repeats the
        same rules for a fast message, but it is never trusted.</td>
        <td><code>Validation/InputValidator.cs</code></td></tr>
    <tr><td>B. Error handling</td><td>One middleware catches every unhandled exception. The user gets a short,
        general message plus a reference code. The stack trace, SQL error and inner exception go to a file log that
        the user can never reach.</td><td><code>Middleware/ExceptionHandlingMiddleware.cs</code></td></tr>
    <tr><td>C. SQL injection prevention</td><td>All queries are parameterised. The project also contains a
        side-by-side demonstration endpoint that runs the same search the wrong way and the right way, so the
        difference can be shown live.</td><td><code>Controllers/SecurityDemoController.cs</code></td></tr>
    <tr><td>D. Cryptography</td><td>Passwords are hashed with bcrypt (never encrypted). The national ID - one
        sensitive field - is encrypted at rest with AES-256-GCM, and the key lives in a file outside the database
        and outside the source code.</td><td><code>Services/EncryptionService.cs</code>,
        <code>Services/KeyProvider.cs</code>, <code>Services/PasswordHasher.cs</code></td></tr>
  </tbody>
</table>

<div class="callout">
  <strong>The one-sentence version</strong>
  <p>“Works correctly” and “is secure” are two different questions. This project answers both for a small
  student portal, and every security answer is a few lines of code we can point at.</p>
</div>

<h3>Why the project is deliberately small</h3>
<p>A course project has to be explained out loud. Every extra table, library or layer is another thing the team
must defend. So the rules we set ourselves were: three database tables, five screens, no UI framework, no
background jobs, no message queues. When something could be done in one obvious line or three clever ones, we
chose the obvious line.</p>
""")

    # ---------------------------------------------------------------- 2
    parts.append("""
<h2 id="team">2. The team and who does what</h2>

<table>
  <thead><tr><th>Member</th><th>Main responsibility</th><th>Files to be able to explain</th></tr></thead>
  <tbody>
    <tr><td>Antonios Reda</td><td>Back-end security core: encryption, key handling, password hashing</td>
        <td><code>EncryptionService.cs</code>, <code>KeyProvider.cs</code>, <code>PasswordHasher.cs</code></td></tr>
    <tr><td>Abanoub Ibrahim</td><td>Authentication and authorisation: JWT, roles, login flow</td>
        <td><code>AuthController.cs</code>, <code>TokenService.cs</code>, <code>Program.cs</code></td></tr>
    <tr><td>Hussein Taha</td><td>Input validation and the database model</td>
        <td><code>InputValidator.cs</code>, <code>AppDbContext.cs</code>, <code>DbSeeder.cs</code></td></tr>
    <tr><td>Abdelrahman El-Sayed</td><td>Error handling, logging, the security demonstration endpoints</td>
        <td><code>ExceptionHandlingMiddleware.cs</code>, <code>FileLoggerProvider.cs</code>,
        <code>SecurityDemoController.cs</code></td></tr>
    <tr><td>Ahmed Abdelmoneim</td><td>React front end: routing, forms, the administrator dashboard</td>
        <td><code>frontend/src/pages/*</code>, <code>api.js</code>, <code>auth.jsx</code></td></tr>
    <tr><td>Mina Romany</td><td>Running the project on Windows, testing, screenshots, presentation</td>
        <td><code>HOW-TO-RUN-WINDOWS.md</code>, the test checklist in section 13</td></tr>
  </tbody>
</table>

<div class="callout warn">
  <strong>Adjust the split if needed</strong>
  <p>This division follows the files each member would most naturally defend. If the real split was different,
  change this table - it is only text, and the code does not depend on it.</p>
</div>
""")

    # ---------------------------------------------------------------- 3
    parts.append("""
<h2 id="architecture">3. Architecture</h2>

<p>Two processes talk over HTTP. The browser runs the React application; the React application calls the ASP.NET
Core API; the API is the only thing that touches the database. The browser never sees a connection string.</p>

<div class="arch">
  <div class="box">
    <h4>Front end - React</h4>
    <ul>
      <li>Vite dev server on <code>:5173</code></li>
      <li>Login, register, profile, admin dashboard</li>
      <li>Holds the JWT in <code>localStorage</code></li>
      <li>Client-side validation for fast feedback</li>
    </ul>
  </div>
  <div class="box">
    <h4>Back end - ASP.NET Core 8</h4>
    <ul>
      <li>API on <code>:5080</code></li>
      <li>Error middleware, JWT auth, rate limiter</li>
      <li>Validation, hashing, encryption</li>
      <li>EF Core for data access</li>
    </ul>
  </div>
  <div class="box">
    <h4>Database</h4>
    <ul>
      <li>SQL Server (LocalDB on Windows)</li>
      <li>SQLite as a zero-install fallback</li>
      <li>Three tables: Users, Students, Grades</li>
      <li>National ID stored encrypted</li>
    </ul>
  </div>
</div>

<p>In development the Vite server forwards every <code>/api/...</code> request to port 5080, so the browser sees a
single origin and CORS never gets in the way. For the presentation we build the React app once
(<code>npm run build</code>), copy the output into <code>backend/wwwroot</code>, and then one command -
<code>dotnet run</code> - serves both the pages and the API on port 5080.</p>

<h3>Folder layout</h3>
""" + code("README.md", "secure-student-portal/", "```").replace('<div class="code-label">README.md</div>', '<div class="code-label">folder layout (from README.md)</div>') + """
<h3>Why an API and not server-rendered pages</h3>
<p>Because it keeps the security story clean. The API has one entrance for every request, which is where the
error middleware, the authentication, the rate limiter and the validation live. A single entrance is easy to
explain and easy to check. It also matches what the course asks for: a React front end with a .NET back end.</p>
""")

    # ---------------------------------------------------------------- 4
    parts.append("""
<h2 id="database">4. The database</h2>

<p>Three tables. That is enough to show a relationship, a join, an encrypted column and a cascade delete, and
small enough to draw on a whiteboard.</p>

<table>
  <thead><tr><th>Table</th><th>Columns</th><th>Notes</th></tr></thead>
  <tbody>
    <tr><td><code>Users</code></td>
        <td>Id, Email, PasswordHash, Role, CreatedAtUtc</td>
        <td>One row per login. <code>Email</code> is unique and always stored in lower case.
            <code>PasswordHash</code> holds a bcrypt string, never a password. <code>Role</code> is
            <code>Student</code> or <code>Admin</code>.</td></tr>
    <tr><td><code>Students</code></td>
        <td>Id, UserId, StudentNumber, FullName, Department, Level, Gpa, Phone, Address,
            NationalIdEncrypted, CreatedAtUtc</td>
        <td>One row per student profile, one-to-one with <code>Users</code>.
            <code>StudentNumber</code> is unique. <code>NationalIdEncrypted</code> holds a base64 blob, never the
            number itself.</td></tr>
    <tr><td><code>Grades</code></td>
        <td>Id, StudentId, CourseName, CreditHours, Score, Semester</td>
        <td>Many rows per student. Read-only for the student, managed by the administrator.</td></tr>
  </tbody>
</table>

<p>The model is defined in one file, and the two unique indexes are the first line of defence against duplicate
accounts and duplicate student numbers - the application checks first for a friendly message, the database
guarantees it anyway.</p>
""" + code("backend/Data/AppDbContext.cs", "modelBuilder.Entity<User>", "modelBuilder.Entity<Grade>") + """
<h3>Seeded data</h3>
<p>On the first run the application fills an empty database with one administrator and the six project members as
students, each with five grades, so the dashboard is never empty during a demonstration. The seeder does nothing
if the <code>Users</code> table already has rows, so restarting the API never duplicates anything.</p>
""" + code("backend/Data/DbSeeder.cs", "public const string AdminEmail", "public static void Seed") + """
<div class="callout">
  <strong>Two database options, one model</strong>
  <p><code>Database:Provider</code> in <code>appsettings.json</code> chooses the engine. <code>SqlServer</code> is
  the normal choice on Windows and uses EF Core migrations. <code>Sqlite</code> creates a local file and is there
  so the project can be run on a machine without SQL Server - useful during development on Linux, and a rescue
  plan if LocalDB refuses to install five minutes before the presentation.</p>
</div>
""")

    # ---------------------------------------------------------------- 5
    parts.append("""
<h2 id="screens">5. The screens, one by one</h2>

<p>These are real screenshots of the running application, not mock-ups. The demo accounts are created by the
seeder: <code>admin@portal.local / Admin@12345</code> and
<code>antonios.reda@student.local / Student@12345</code>.</p>

<h3>5.1 Sign in</h3>
<figure>
  <img src="docs/screenshots/01-login.png" alt="Login screen">
  <figcaption>The login screen. The demo accounts are listed so the supervisor can try both roles immediately.</figcaption>
</figure>
<p>The form sends the e-mail and the password to <code>POST /api/auth/login</code>. On success the API returns a
JWT, the React app stores it and routes the user to the profile or the dashboard depending on the role inside the
token.</p>

<h3>5.2 Registration, and what a wrong value looks like</h3>
<figure>
  <img src="docs/screenshots/02-registration-validation.png" alt="Registration form showing validation errors">
  <figcaption>Wrong e-mail, wrong student number and a 3-digit national ID: each field explains itself before
  anything is sent to the server.</figcaption>
</figure>
<p>The browser checks the same rules the server checks. This is a convenience, not a security control: anyone can
turn JavaScript off or send the request directly. Section 7 shows the server doing the real check.</p>

<h3>5.3 The student profile</h3>
<figure>
  <img src="docs/screenshots/07-student-profile.png" alt="Student profile page">
  <figcaption>The student sees his own record and grades. Only the mobile number and the address can be edited;
  everything else is marked read-only.</figcaption>
</figure>
<p>Notice the <span class="pillrow" style="display:inline-flex;vertical-align:middle"><span>READ-ONLY</span></span>
labels next to the name, e-mail, student number, department and level, and the
<span class="pillrow" style="display:inline-flex;vertical-align:middle"><span>AES-256-GCM</span></span>
label next to the national ID. The read-only fields are not a visual trick: the update request has no such
fields, so the server could not apply them even if someone sent them (section 7.4).</p>

<h3>5.4 The administrator dashboard</h3>
<figure>
  <img src="docs/screenshots/03-admin-dashboard.png" alt="Administrator dashboard">
  <figcaption>Every student record, with the national ID masked and the actions on the right.</figcaption>
</figure>
<p>The dashboard loads <code>GET /api/admin/students</code> and <code>GET /api/admin/stats</code>. The add/edit
form is a panel on top of the same page; delete asks for confirmation and removes the profile and the login
account together.</p>

<figure>
  <img src="docs/screenshots/04-admin-search.png" alt="Administrator search">
  <figcaption>Searching by name. The text is sent to the API as a parameter, never glued into the SQL.</figcaption>
</figure>

<h3>5.5 The security demonstration page</h3>
<p>This page exists for one reason: the requirements ask us to <em>demonstrate</em> the protections, not only to
implement them. It is administrator-only, and the unsafe endpoint is disabled outside the Development
environment.</p>
<figure>
  <img src="docs/screenshots/05-sql-injection-demo.png" alt="SQL injection demonstration">
  <figcaption>The same search run twice with the input <code>' OR '1'='1</code>: the unsafe query returns all six
  students, the parameterised one returns none. Below it, the encrypted national ID and its decrypted value.</figcaption>
</figure>

<figure>
  <img src="docs/screenshots/06-error-handling.png" alt="Error handling demonstration">
  <figcaption>A deliberately broken endpoint. The browser receives a short message; the stack trace stays in the log
  file.</figcaption>
</figure>
""")

    # ---------------------------------------------------------------- 6
    parts.append("""
<h2 id="api">6. The API, endpoint by endpoint</h2>

<p>Seventeen endpoints in four controllers. Every one of them is in the table below, so nothing in the project is
undocumented.</p>

<table>
  <thead><tr><th>Method and path</th><th>Who may call it</th><th>What it does</th><th>Security it exercises</th></tr></thead>
  <tbody>
    <tr><td><code>POST /api/auth/register</code></td><td>anyone</td>
        <td>Validates the form, creates the login account and the student profile</td>
        <td>Input validation, bcrypt, AES encryption of the national ID, unique e-mail and student number</td></tr>
    <tr><td><code>POST /api/auth/login</code></td><td>anyone</td>
        <td>Checks the password and returns a JWT</td>
        <td>bcrypt verification, rate limiting, no user enumeration, generic failure message</td></tr>
    <tr><td><code>POST /api/auth/logout</code></td><td>signed-in user</td>
        <td>Logs the sign-out; the client deletes the token</td><td>Audit trail</td></tr>
    <tr><td><code>GET /api/auth/me</code></td><td>signed-in user</td>
        <td>Returns the role and display name behind the current token</td><td>JWT validation</td></tr>
    <tr><td><code>GET /api/profile</code></td><td>student</td>
        <td>Own profile, own grades, own national ID decrypted</td><td>Ownership from the token, not from the URL</td></tr>
    <tr><td><code>PUT /api/profile</code></td><td>student</td>
        <td>Updates the mobile and the address only</td><td>Mass-assignment protection, validation</td></tr>
    <tr><td><code>PUT /api/profile/password</code></td><td>student</td>
        <td>Changes the password after checking the current one</td><td>bcrypt, password policy</td></tr>
    <tr><td><code>GET /api/profile/grades</code></td><td>student</td>
        <td>Own grades only</td><td>Row-level ownership</td></tr>
    <tr><td><code>GET /api/admin/students</code></td><td>admin</td>
        <td>Paged list, optional search by name or student number</td><td>Role check, parameterised LIKE</td></tr>
    <tr><td><code>GET /api/admin/students/{id}</code></td><td>admin</td>
        <td>One student record</td><td>Role check</td></tr>
    <tr><td><code>GET /api/admin/stats</code></td><td>admin</td>
        <td>Counts and average GPA for the dashboard cards</td><td>Role check</td></tr>
    <tr><td><code>POST /api/admin/students</code></td><td>admin</td>
        <td>Creates a student and a login account</td><td>Validation, encryption, unique constraints</td></tr>
    <tr><td><code>PUT /api/admin/students/{id}</code></td><td>admin</td>
        <td>Updates name, department, level, GPA, contact details</td><td>Validation, role check</td></tr>
    <tr><td><code>DELETE /api/admin/students/{id}</code></td><td>admin</td>
        <td>Deletes the profile and the login account</td><td>Role check, cascade delete, audit log</td></tr>
    <tr><td><code>GET /api/security-demo/sql-injection</code></td><td>admin</td>
        <td>Runs the same search with and without parameters</td><td>The SQL injection demonstration</td></tr>
    <tr><td><code>GET /api/security-demo/encryption-sample</code></td><td>admin</td>
        <td>Shows the stored ciphertext next to the decrypted value</td><td>The encryption demonstration</td></tr>
    <tr><td><code>GET /api/security-demo/crash</code></td><td>admin</td>
        <td>Throws on purpose</td><td>The error-handling demonstration</td></tr>
  </tbody>
</table>

<div class="callout">
  <strong>How the role is checked</strong>
  <p>Each controller carries one attribute. <code>[Authorize(Roles = "Admin")]</code> on the administrator
  controller means the request is rejected with 403 before any of its code runs. There is no
  <code>if (user.IsAdmin)</code> scattered through the methods, because a single missing check would open a hole.</p>
</div>
""" + code("backend/Controllers/AdminController.cs", "/// <summary>\n/// Administrator dashboard", "public AdminController") + """
<p>The student controller is the mirror image: it is <code>[Authorize(Roles = "Student")]</code>, and it never
accepts a student id from the client. It reads the id from the token's <code>studentId</code> claim:</p>
""" + code("backend/Controllers/ProfileController.cs", "private int? CurrentStudentId()", "private ProfileDto ToProfile") + """
<p>That one line is why changing the number in a URL cannot show someone else's record: there is no number in
the URL.</p>
""")

    # ---------------------------------------------------------------- 7
    parts.append("""
<h2 id="validation">7. Security requirement 1: input validation</h2>

<p>Input validation means checking that a value follows the rules before it is processed or stored. The course
gives the rule we followed: <em>assume all input is guilty until proven otherwise</em>, prefer rejecting to
filtering, and validate at the input points.</p>

<h3>7.1 The rules, in one table</h3>
<table>
  <thead><tr><th>Field</th><th>Rule</th><th>Why this rule</th></tr></thead>
  <tbody>
    <tr><td>E-mail</td><td>Something@domain.tld, 256 characters at most</td>
        <td>Enough to reject obvious rubbish without pretending to implement the whole e-mail standard.</td></tr>
    <tr><td>Password</td><td>8 to 72 characters, one capital, one small letter, one digit</td>
        <td>Length is the main defence; the upper limit of 72 is bcrypt's own limit - anything after byte 72 is
        ignored by the algorithm, so we refuse it instead of silently truncating.</td></tr>
    <tr><td>Full name</td><td>3 to 80 letters, spaces, apostrophes, dots, dashes</td>
        <td>Accepts Arabic and Latin names; rejects digits and control characters.</td></tr>
    <tr><td>Student number</td><td><code>STU-2026-001</code></td>
        <td>The faculty's format. A fixed shape also makes the unique index meaningful.</td></tr>
    <tr><td>National ID</td><td>Exactly 14 digits</td>
        <td>The Egyptian format. Length and character set only - we do not pretend to validate the checksum.</td></tr>
    <tr><td>Mobile</td><td><code>01[0125]</code> followed by 8 digits, optional</td>
        <td>Egyptian mobile prefixes. Optional because a student may not have one yet.</td></tr>
    <tr><td>Level</td><td>1 to 5</td><td>Range validation.</td></tr>
    <tr><td>GPA</td><td>0.00 to 4.00</td><td>Range validation; also the database precision.</td></tr>
    <tr><td>Department, address</td><td>Letters only / 200 characters at most</td>
        <td>Length validation, and no punctuation that has no business in a department name.</td></tr>
  </tbody>
</table>

<h3>7.2 Where the rules live</h3>
<p>All of them in one static class, each method returning either <code>null</code> (the value is fine) or a short
message the user can read. One place to read, one place to change.</p>
""" + code("backend/Validation/InputValidator.cs", "public static class InputValidator", "public const int MinPasswordLength") + code("backend/Validation/InputValidator.cs", "public static string? ValidatePassword", "public static string? ValidateFullName") + """
<h3>7.3 The controller runs the rules before it touches the database</h3>
<p>The register endpoint collects every problem at once and returns a 400 with a list of fields, so the form can
highlight each one. Only when the list is empty does the code go near the database.</p>
""" + code("backend/Controllers/AuthController.cs", "var errors = new Dictionary<string, string[]>();\n\n        Add(errors, \"fullName\"", "var email = InputValidator.NormaliseEmail(request.Email!);") + """
<div class="callout danger">
  <strong>Why client-side validation is not enough</strong>
  <p>The React form checks the same rules, and it is genuinely useful - the user sees the mistake immediately.
  But the browser belongs to the attacker. Turn JavaScript off, open the developer tools, or send the request
  with <code>curl</code>, and the browser check never happens. The server check is the one that counts; the
  browser check is a courtesy.</p>
</div>

<h3>7.4 Validation also stops "over-posting"</h3>
<p>This is the part teams usually miss. If the update endpoint accepted the whole <code>Student</code> object, a
student could post <code>{"gpa": 4.0, "role": "Admin"}</code> and the model binder would happily fill those
properties. The project avoids it by defining a request object that contains <em>only</em> the two fields a
student may change:</p>
""" + code("backend/Dtos/StudentDtos.cs", "/// <summary>\n/// Only two fields", "public record ChangePasswordRequest") + """
<p>The administrator has a wider request object, but it is still an explicit list - name, department, level, GPA,
contact details - and it does not contain the role or the password hash. There is no code path anywhere that
lets a client write those two columns.</p>
""")

    # ---------------------------------------------------------------- 8
    parts.append("""
<h2 id="errors">8. Security requirement 2: error handling</h2>

<p>An unhandled exception in a web application is not only a crash. It is also an information leak: the default
developer page shows the stack trace, the SQL statement, the table names and the connection string. That is a map
for an attacker.</p>

<p>The requirement has three parts, and the project answers each one in one place:</p>
<ol class="steps">
  <li><b>A clear but general message to the user.</b> “Something went wrong on our side. Please try again
      later.” Nothing about SQL, nothing about files, nothing about the framework.</li>
  <li><b>The technical details in a protected log.</b> The full exception, with its stack trace and inner
      exceptions, is written to <code>backend/logs/app-YYYY-MM-DD.log</code>.</li>
  <li><b>A reference that links the two.</b> Every error gets an eight-character code such as
      <code>REF 7F3A1C9B</code>. The user quotes it, the administrator finds the exact line in the log. The
      support conversation works without the details ever reaching the browser.</li>
</ol>

<h3>8.1 The middleware</h3>
""" + code("backend/Middleware/ExceptionHandlingMiddleware.cs", "public class ExceptionHandlingMiddleware") + """
<h3>8.2 Why a middleware and not a try/catch in every action</h3>
<p>A try/catch in each controller method is 20 copies of the same code, and the one method somebody forgets is
the one that leaks. The middleware sits at the top of the pipeline, so it sees every exception from every
controller, from model binding and from the database layer. It is registered before anything else in
<code>Program.cs</code>:</p>
""" + code("backend/Program.cs", "app.UseMiddleware<ExceptionHandlingMiddleware>();", "app.MapControllers();") + """
<h3>8.3 The log file</h3>
<p>A forty-line logger writes the details to disk. It is deliberately simple: one line per event, one file per
day, and a lock so two requests cannot write over each other. On a real deployment the folder would be readable
only by the service account, and the log would ship to a central server.</p>
""" + code("backend/Services/FileLoggerProvider.cs", "public void Log<TState>", "            }\n        }\n    }\n}") + """
<h3>8.4 What we deliberately do not do</h3>
<table>
  <thead><tr><th>Do not</th><th>Because</th></tr></thead>
  <tbody>
    <tr><td>Return <code>exception.ToString()</code> to the client</td>
        <td>It contains paths, table names and the framework version.</td></tr>
    <tr><td>Use the developer exception page in production</td>
        <td>The same information, in a pretty page.</td></tr>
    <tr><td>Swallow the exception and return 200</td>
        <td>The user thinks the change was saved; the data is gone.</td></tr>
    <tr><td>Show “e-mail not found” on a failed login</td>
        <td>It tells an attacker which accounts exist. The project returns one message for both cases.</td></tr>
  </tbody>
</table>

<div class="callout ok">
  <strong>Try it in the running project</strong>
  <p>Open <b>Security demo → Trigger a server error</b>. The page shows the short message and the reference. Then
  open <code>backend/logs/</code> and search for the same reference: the stack trace is there, with the file and
  line number of the <code>throw</code>.</p>
</div>
""")

    # ---------------------------------------------------------------- 9
    parts.append("""
<h2 id="sqli">9. Security requirement 3: SQL injection prevention</h2>

<h3>9.1 The attack, in one paragraph</h3>
<p>SQL injection happens when user text becomes part of the SQL statement. If the code builds
<code>"... WHERE FullName LIKE '%" + input + "%'"</code> and the input is <code>' OR '1'='1</code>, the database
receives a condition that is true for every row. The same trick with <code>'; DROP TABLE Students;--</code>
deletes a table, and with a <code>UNION SELECT</code> it reads another table entirely.</p>

<h3>9.2 The same search, both ways</h3>
<p>The demonstration endpoint runs one search twice so the difference can be seen on screen. The unsafe version is
switched off unless <code>Demo:EnableUnsafeEndpoints</code> is true, and that flag is set only in
<code>appsettings.Development.json</code>.</p>
""" + code("backend/Controllers/SecurityDemoController.cs", "var unsafeSql =", "return Ok(new") + """
<p>Two details worth noticing:</p>
<ul>
  <li>The unsafe version catches its own exception and shows the database message. That is intentional in a
      demonstration - it shows that a broken concatenated query also leaks schema information - and it is one more
      reason the endpoint is Development-only.</li>
  <li>The safe version puts the <code>%</code> wildcards in the <em>parameter value</em>, not in the SQL text. The
      database treats the whole string as data to compare, so the quotes in the attack input are just characters
      inside a name that nobody has.</li>
</ul>

<h3>9.3 The result, on the real database</h3>
<figure>
  <img src="docs/screenshots/05-sql-injection-demo.png" alt="SQL injection comparison">
  <figcaption>Attack input <code>' OR '1'='1</code>: six rows from the unsafe query, zero from the parameterised
  one. The safe query returned nothing because no student is called <code>' OR '1'='1</code> - which is exactly
  the point.</figcaption>
</figure>

<h3>9.4 Every other query in the project is parameterised too</h3>
<p>The demonstration is not a special case. The administrator's search uses EF Core, which sends the search text
as a parameter:</p>
""" + code("backend/Controllers/AdminController.cs", "if (!string.IsNullOrWhiteSpace(search))", "var total = await query.CountAsync();") + """
<p>and the demonstration endpoint itself builds its parameter through ADO.NET:</p>
""" + code("backend/Controllers/SecurityDemoController.cs", "if (parameterValue is not null)", "await using var reader") + """
<div class="callout">
  <strong>The rule we followed everywhere</strong>
  <p>SQL text is written by us and never contains a value. Values travel as parameters. If a future feature needs
  a dynamic sort column or a dynamic table name - which cannot be parameterised - the allowed values go in a
  whitelist and are chosen by name, never copied from the request.</p>
</div>
""")

    # ---------------------------------------------------------------- 10
    parts.append("""
<h2 id="crypto">10. Security requirement 4: cryptography</h2>

<p>Two different jobs, two different tools. This distinction is the part of the requirement that is most often
got wrong, so the project makes it explicit.</p>

<table>
  <thead><tr><th>Data</th><th>Tool</th><th>Reversible?</th><th>Why</th></tr></thead>
  <tbody>
    <tr><td>Password</td><td>bcrypt hash, work factor 12</td><td>No</td>
        <td>Nobody, including the administrator, ever needs to read a password. Only “does this match?” matters.
            A hash is one-way, so a stolen database does not hand over the passwords.</td></tr>
    <tr><td>National ID</td><td>AES-256-GCM encryption</td><td>Yes, with the key</td>
        <td>The application must show the number to its owner, so it has to be reversible. Encryption at rest
            keeps it unreadable to anyone who only has the database file.</td></tr>
  </tbody>
</table>

<h3>10.1 Passwords: bcrypt, never AES</h3>
""" + code("backend/Services/PasswordHasher.cs", "public class PasswordHasher") + """
<p>Three properties matter here. bcrypt is <b>slow on purpose</b> (work factor 12 means 4096 rounds of key
setup), so guessing is expensive even with a fast GPU. It is <b>salted</b> automatically, so two students with
the same password get different hashes and a pre-computed table is useless. And it is <b>one-way</b>: there is no
<code>Decrypt</code> method, because there must not be one.</p>

<h3>10.2 The national ID: AES-256-GCM</h3>
<p>GCM is an authenticated mode: besides hiding the data it produces a 16-byte tag, so if even one bit of the
stored ciphertext is changed, decryption throws instead of quietly returning wrong data. The stored value is the
base64 of nonce + ciphertext + tag.</p>
""" + code("backend/Services/EncryptionService.cs", "public class EncryptionService", "/// <summary>Shows only the last 4 digits") + """
<h3>10.3 Where the key lives</h3>
<p>The requirement says the key must be separate from the database and from the source code. The project loads it
in this order:</p>
<ol>
  <li>the environment variable <code>SSP_AES_KEY</code> (base64 of 32 bytes) - best for moving a demo to another
      machine;</li>
  <li>a key file, by default <code>%APPDATA%\\SecureStudentPortal\\aes.key</code> - outside the project folder,
      so it is never committed by accident;</li>
  <li>if neither exists, a new key is generated, saved to that file, and a warning is written to the log.</li>
</ol>
""" + code("backend/Services/KeyProvider.cs", "// 1) Environment variable wins", "// 3) First run") + """
<div class="callout danger">
  <strong>If the key file is lost, the national IDs are lost</strong>
  <p>That is what encryption at rest means, and it is worth saying out loud in the presentation: the key is a
  backup item. Copy it to the team's shared drive before deleting anything, and never put it in the same folder
  as the database.</p>
</div>

<h3>10.4 What the database actually contains</h3>
<figure>
  <img src="docs/screenshots/05-sql-injection-demo.png" alt="Encrypted value next to the decrypted value">
  <figcaption>Bottom of the security page: the stored column value and the same value after decryption with the
  key file. The plain number never appears in the table.</figcaption>
</figure>

<h3>10.5 Who is allowed to see the national ID</h3>
<p>The owner sees his own number, decrypted. The administrator, who can edit the record, sees
<code>**********4567</code>: enough to confirm the right person, not enough to copy the number. One line does
that:</p>
""" + code("backend/Services/EncryptionService.cs", "public static string Mask", None) + """
<h3>10.6 The transport is protected too</h3>
<p>AES protects the data on disk; HTTPS protects it on the wire. The project runs on plain HTTP for the local
demonstration, and the run guide explains that any real deployment needs HTTPS - otherwise the password travels
in clear text and every hash and key in this section is beside the point.</p>
""")

    # ---------------------------------------------------------------- 11
    parts.append("""
<h2 id="extra">11. Four extra protections we added</h2>

<p>They are not in the four requirements, but they were a few lines each and they close holes a reviewer would
notice immediately.</p>

<h3>11.1 JWT authentication and role authorisation</h3>
<p>The API is stateless: on login it signs a token containing the user id, the e-mail and the role, and the client
sends it back in the <code>Authorization</code> header. <code>[Authorize(Roles = "Admin")]</code> then checks the
signature and the role before the action runs.</p>
""" + code("backend/Program.cs", "var jwtSection = builder.Configuration.GetSection(\"Jwt\");", "builder.Services.AddAuthorization();") + """
<h3>11.2 A rate limit on the login</h3>
<p>Ten attempts per minute per client. Without it, bcrypt's slowness is the only thing between an attacker and a
dictionary attack; with it, guessing becomes impractical on a normal connection. It is ten lines in
<code>Program.cs</code> and one attribute on the action.</p>

<h3>11.3 No user enumeration on login</h3>
<p>The same message - “Invalid e-mail or password.” - for an unknown e-mail and for a wrong password. The code
also runs a bcrypt verification against a dummy hash when the account does not exist, so the response time does
not reveal which case it was:</p>
""" + code("backend/Controllers/AuthController.cs", "if (user is null)", "if (!_passwordHasher.Verify(request.Password, user.PasswordHash))") + """
<h3>11.4 CORS limited to the front end</h3>
<p>Only <code>http://localhost:5173</code> may call the API from a browser. Without that restriction any page a
student visits could call the API with the credentials the browser already holds.</p>

<div class="callout warn">
  <strong>One honest limitation</strong>
  <p>Signing out deletes the token in the browser, but a copied token stays valid until it expires (one hour).
  A production system would keep a token revocation list or use short tokens with refresh tokens. We chose the
  simple version and say so, rather than pretending logout is stronger than it is.</p>
</div>
""")

    # ---------------------------------------------------------------- 12
    parts.append("""
<h2 id="lifecycle">12. One login request, step by step</h2>

<p>This is the walkthrough to use if the supervisor says “explain what happens when I press Sign in”.</p>

<ol class="steps">
  <li><b>The browser.</b> The React form calls <code>POST /api/auth/login</code> with the e-mail and the password
      as JSON. In development Vite forwards the call to port 5080.</li>
  <li><b>The pipeline.</b> ASP.NET Core runs the middlewares in order: the error middleware wraps everything,
      CORS checks the origin, the rate limiter counts the attempt, and the authentication middleware looks for a
      token. For this endpoint it finds none, which is fine - the action is anonymous.</li>
  <li><b>Model binding.</b> The JSON becomes a <code>LoginRequest</code>. If the body is not valid JSON, the
      framework answers 400 before our code runs.</li>
  <li><b>The action.</b> The e-mail is normalised to lower case and looked up with a parameterised query. The
      password is checked with bcrypt. Either the account is missing, the password is wrong, or both checks pass.</li>
  <li><b>On failure.</b> One generic 401 message, one warning line in the log with the e-mail and the client IP,
      and the same amount of work as a success so the timing does not leak which accounts exist.</li>
  <li><b>On success.</b> <code>TokenService</code> builds a JWT with the user id, the e-mail and the role, signed
      with HMAC-SHA256 and valid for one hour. The API returns the token and the display name.</li>
  <li><b>The client.</b> The token goes into <code>localStorage</code>, the React context updates, and the router
      sends the user to <code>/admin</code> or <code>/</code> depending on the role inside the token.</li>
  <li><b>Every later request.</b> The token travels in the <code>Authorization: Bearer</code> header. The
      authentication middleware verifies the signature and the expiry, the authorisation attribute checks the
      role, and the action reads the user id from the claims - never from the URL.</li>
</ol>
""")

    # ---------------------------------------------------------------- 13
    parts.append("""
<h2 id="testing">13. How to test everything in ten minutes</h2>

<p>Run the project (see <code>HOW-TO-RUN-WINDOWS.md</code>), then follow this list. Each step names what you
should see, so a failure is obvious.</p>

<table>
  <thead><tr><th>#</th><th>Do this</th><th>Expected result</th><th>Requirement shown</th></tr></thead>
  <tbody>
    <tr><td>1</td><td>Register with the e-mail <code>not-an-email</code></td>
        <td>The field turns red with “Enter a valid e-mail address”.</td><td>A</td></tr>
    <tr><td>2</td><td>Register with password <code>12345678</code></td>
        <td>“Password must contain at least one capital letter.”</td><td>A</td></tr>
    <tr><td>3</td><td>Register with student number <code>12345</code></td>
        <td>“Student number must look like STU-2026-001.”</td><td>A</td></tr>
    <tr><td>4</td><td>Send the same bad values with <code>curl</code> or Postman, skipping the browser</td>
        <td>The API returns 400 with the same field errors: the server does not trust the browser.</td><td>A</td></tr>
    <tr><td>5</td><td>Register twice with the same e-mail</td>
        <td>“An account with this e-mail already exists.”</td><td>A</td></tr>
    <tr><td>6</td><td>Sign in as a student, try to open <code>/admin</code></td>
        <td>You are sent back to the profile; the API answers 403 if called directly.</td><td>Extra</td></tr>
    <tr><td>7</td><td>Change the mobile number in the profile and save</td>
        <td>“Your contact details were saved.” and the value persists after a refresh.</td><td>A</td></tr>
    <tr><td>8</td><td>Sign in as the administrator, search for <code>Abanoub</code></td>
        <td>One row.</td><td>C</td></tr>
    <tr><td>9</td><td>Security demo: press “Attack input”</td>
        <td>Unsafe query returns 6 rows, safe query returns 0.</td><td>C</td></tr>
    <tr><td>10</td><td>Security demo: press “Trigger a server error”</td>
        <td>A short message with a reference; the stack trace is in <code>backend/logs/</code>.</td><td>B</td></tr>
    <tr><td>11</td><td>Security demo: compare the stored value with the decrypted one</td>
        <td>The column holds a base64 blob; the decrypted value is the 14-digit number.</td><td>D</td></tr>
    <tr><td>12</td><td>Open the SQLite file (or SQL Server) and look at <code>Users.PasswordHash</code></td>
        <td>Strings starting with <code>$2a$12$</code>. No readable password anywhere.</td><td>D</td></tr>
    <tr><td>13</td><td>Rename the key file and restart the API, then open the profile</td>
        <td>The API logs a decryption failure; the old ciphertext cannot be read. Rename it back.</td><td>D</td></tr>
  </tbody>
</table>
""")

    # ---------------------------------------------------------------- 14
    parts.append("""
<h2 id="limits">14. Limitations and what we would add next</h2>

<p>Being honest about the limits is part of a security project, and it is usually the question that separates a
team that understands the code from a team that copied it.</p>

<table>
  <thead><tr><th>Limitation</th><th>Impact</th><th>What a production system would do</th></tr></thead>
  <tbody>
    <tr><td>The JWT lives in <code>localStorage</code></td>
        <td>Readable by any script on the page, so a cross-site scripting bug would leak it.</td>
        <td>Store it in an <code>HttpOnly</code> cookie, or keep tokens in memory with a refresh token.</td></tr>
    <tr><td>No token revocation</td><td>A copied token works until it expires (one hour).</td>
        <td>A revocation list, or five-minute access tokens with refresh.</td></tr>
    <tr><td>Plain HTTP in the demo</td><td>Everything on the wire is readable.</td>
        <td>HTTPS everywhere, HSTS, a real certificate.</td></tr>
    <tr><td>No password reset flow</td><td>A student who forgets the password needs the administrator.</td>
        <td>E-mail reset with a single-use, time-limited token.</td></tr>
    <tr><td>No audit table</td><td>Actions are in a text log, not queryable.</td>
        <td>An <code>AuditLog</code> table with the actor, the action and the before/after values.</td></tr>
    <tr><td>The national ID is validated by length only</td>
        <td>A 14-digit nonsense value is accepted.</td>
        <td>Check the checksum digit and the birth-date part.</td></tr>
    <tr><td>One encryption key, no rotation</td><td>Changing the key means re-encrypting every row.</td>
        <td>A key version column, and a background re-encryption job.</td></tr>
    <tr><td>No automated tests</td><td>Every check is manual.</td>
        <td>A few xUnit tests around the validators, the hasher and the login endpoint.</td></tr>
  </tbody>
</table>
""")

    # ---------------------------------------------------------------- 15
    parts.append("""
<h2 id="glossary">15. Small glossary</h2>

<table>
  <thead><tr><th>Term</th><th>Meaning in this project</th></tr></thead>
  <tbody>
    <tr><td>Input validation</td><td>Checking that a value follows the rules before using it.</td></tr>
    <tr><td>Parameterised query</td><td>A query whose values travel separately from the SQL text, so they cannot
        change its meaning.</td></tr>
    <tr><td>Hashing</td><td>A one-way transformation. Used for passwords. Cannot be reversed.</td></tr>
    <tr><td>Encryption</td><td>A reversible transformation. Used for the national ID. Needs a key.</td></tr>
    <tr><td>Nonce</td><td>A number used once. 12 random bytes per encryption, so the same value encrypted twice
        gives two different results.</td></tr>
    <tr><td>Authentication tag</td><td>16 bytes produced by GCM that prove the ciphertext was not modified.</td></tr>
    <tr><td>JWT</td><td>A signed token that carries the user id and the role.</td></tr>
    <tr><td>Over-posting</td><td>Sending extra fields in a request hoping the server will save them.</td></tr>
    <tr><td>Enumeration</td><td>Discovering which accounts exist by comparing responses.</td></tr>
    <tr><td>Middleware</td><td>Code that runs around every request, such as error handling or authentication.</td></tr>
  </tbody>
</table>

<footer>
  <p><b>Secure Student Portal</b> - Software Security course project.<br>
  Every code block in this document was read from the project source when the document was generated, so what you
  read here is what runs. Screenshots are from the running application.</p>
</footer>
</div>
</body>
</html>
""")

    return "\n".join(parts)


if __name__ == "__main__":
    OUT.write_text(build(), encoding="utf-8")
    print(f"wrote {OUT} ({OUT.stat().st_size} bytes)")
