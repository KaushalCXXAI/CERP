# 1. Inspection summary and confirmation

- The workspace is clearly the **College ERP System** project: root folder `C:\Users\kaushal\source\repos\CERP`, with `CERP.csproj`, `CERP.slnx`, MVC folders, SQL scripts, and “College ERP System” in `Views/Shared/_Layout.cshtml:6` and `Database/CollegeERP_DB.sql:2`.
- Inspection was **static and read-only**: files, configuration, views, source, SQL scripts, and directory structure only.
- **Runtime status: Not tested.** No build, run, restore, migration, SQL execution, or database connection was performed.
- **Git status: Not found.** No `.git` directory was present in the project root, so no commit history or author contributions were inspected or fabricated.
- Findings below are marked **Verified**, **Partially verified**, or **Not found** with evidence paths.
- No credentials, password values, password hashes, or full connection-string values are reproduced; where configuration contains them, only key names are reported and values are redacted.

---

# 2. Project overview

## Project identity

- **Exact title supported by files:** `College ERP System` — `Views/Shared/_Layout.cshtml:6`, `Database/CollegeERP_DB.sql:2`, `SyllabusMapping.md:3`.
- **Project/assembly name:** `CERP` — `CERP.csproj:14-15`, `Properties/AssemblyInfo.cs:8-12`.
- **Solution file:** `CERP.slnx` containing one project reference to `CERP.csproj` — `CERP.slnx:1-3`.

## Short description

A traditional ASP.NET MVC 5 web application for academic administration. It provides role-based login, dashboards, student/faculty/subject records, attendance marking and summaries, examination marks, and college notices. Evidence: `Controllers/`, `DAL/`, `BLL/`, `Views/`, `Database/CollegeERP_DB.sql`.

## Problem it is intended to address

To centralize college academic records and routine department operations in one web system instead of separate manual records. This is inferred from the implemented modules and the UI text “Academic Management Suite” in `Views/Shared/_LoginLayout.cshtml:16-33` and the navigation in `Views/Shared/_Sidebar.cshtml:32-92`.

## Intended users / roles

Only three roles are implemented and checked in code:

| Role | Evidence | Actual access in code |
|---|---|---|
| Admin | `Models/CurrentUser.cs:13-16`, `Filters/ErpAuthorizeAttribute.cs:29-40` | Full student/faculty/subject CRUD, notices CRUD, attendance/marks access |
| Faculty | `Models/CurrentUser.cs:18-21`, `Controllers/AttendanceController.cs:12` | Assigned students/subjects, attendance, marks, read notices; no faculty CRUD |
| Student | `Models/CurrentUser.cs:23-26`, `Controllers/StudentPortalController.cs:11` | Student portal: dashboard, own attendance, own marks, notices |

## Actual project type and architecture

**Verified:** Traditional ASP.NET MVC 5 on .NET Framework 4.8 using C#, Razor views, custom session authentication, ADO.NET repositories, and Microsoft SQL Server schema scripts.

Evidence:
- `CERP.csproj:16` — `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`
- `Web.config:17-22` — `targetFramework="4.8"`, MVC 5.2.9 assembly
- `packages.config:3-7` — MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9
- `Global.asax.cs:10-17` — `MvcApplication : System.Web.HttpApplication`
- `DAL/DbHelper.cs:12-25` — `SqlConnection` and `SqlParameter` helpers
- No `Program.cs`, `Startup.cs`, `.aspx`, `DbContext`, Entity Framework, or ASP.NET Core project files found.

---

# 3. Verified tools and technologies

| Component | Technology actually found | Evidence / file |
|---|---|---|
| Programming language | C# | All `.cs` files; compile items in `CERP.csproj:138-186` |
| .NET version / target framework | .NET Framework 4.8 | `CERP.csproj:16`; `Web.config:17`, `Web.config:22` |
| Web framework | ASP.NET MVC 5.2.9 on `System.Web` | `packages.config:3`; `Web.config:19`; `Views/web.config:12-13`; `Global.asax.cs:5,10` |
| Application architecture | MVC with separate Controllers, Models, Views, BLL services, DAL repositories, custom session auth filter | `Controllers/`, `Models/`, `Views/`, `BLL/`, `DAL/`, `Filters/`; `App_Start/FilterConfig.cs:9` |
| Front end | Razor/HTML, custom CSS, Bootstrap 5.3.3, Bootstrap Icons, jQuery 3.7.1, jQuery Validation / Unobtrusive Validation | `Views/Shared/_Layout.cshtml:7-9,27-30`; `Content/site.css`; `Content/bootstrap.min.css`; `Scripts/bootstrap.bundle.min.js:2`; `Scripts/jquery-3.7.1.min.js:1`; `CERP.csproj:93-101` |
| Data access | ADO.NET: `SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlTransaction`, `SqlParameter`; no EF found | `DAL/DbHelper.cs:12-30`; `DAL/StudentDAL.cs:130-162`; `DAL/AttendanceDAL.cs:54-127`; `packages.config` has no EF |
| Database | Microsoft SQL Server; database name `CollegeERP_DB`; provider `System.Data.SqlClient` | `Database/CollegeERP_DB.sql:10-20`; `Web.config:8` — value redacted; `DAL/DbHelper.cs:10-20` |
| IDE / development tools | Visual Studio web application project, IIS Express, NuGet `packages.config`, Roslyn/CodeDom compiler provider | `CERP.csproj:10-23,210-226`; `CERP.csproj.user:4-20`; `packages.config`; `CERP.slnx` |
| Version control | **Not found** — no `.git` directory in the workspace root | Root directory listing for `C:\Users\kaushal\source\repos\CERP` |
| Other relevant libraries | Microsoft.AspNet.Razor 3.2.9, Microsoft.AspNet.WebPages 3.2.9, Microsoft.Web.Infrastructure 2.0.0, Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 | `packages.config:4-7`; `CERP.csproj:65-88` |
| Bundle configuration | **Not found** — no `BundleConfig.cs`; assets are linked directly in layouts | `App_Start/` contains only `FilterConfig.cs` and `RouteConfig.cs`; `Views/Shared/_Layout.cshtml:7-9,27-30` |
| Runtime status | **Not tested** | Static inspection only; no application launch due read-only rules |

---

# 4. Project directory tree

Generated folders `bin/`, `obj/`, `packages/`, and `.vs/` were excluded from the tree because they contain build/dependency/IDE artifacts. `App_Data/` exists but is empty.

```text
CERP/
├─ CERP.slnx
├─ CERP.csproj
├─ CERP.csproj.user
├─ packages.config
├─ Global.asax
├─ Global.asax.cs
├─ Web.config
├─ Web.Debug.config
├─ Web.Release.config
├─ SyllabusMapping.md
├─ App_Start/
│  ├─ FilterConfig.cs
│  └─ RouteConfig.cs
├─ BLL/
│  ├─ AuthService.cs
│  ├─ AttendanceService.cs
│  ├─ LoginResult.cs
│  ├─ MarksService.cs
│  └─ PasswordHasher.cs
├─ Controllers/
│  ├─ AccountController.cs
│  ├─ AttendanceController.cs
│  ├─ DashboardController.cs
│  ├─ FacultyController.cs
│  ├─ HomeController.cs
│  ├─ MarksController.cs
│  ├─ NoticeController.cs
│  ├─ StudentAccountController.cs
│  ├─ StudentController.cs
│  ├─ StudentPortalController.cs
│  └─ SubjectController.cs
├─ DAL/
│  ├─ AttendanceDAL.cs
│  ├─ DashboardDAL.cs
│  ├─ DataAccessException.cs
│  ├─ DbHelper.cs
│  ├─ DepartmentDAL.cs
│  ├─ FacultyDAL.cs
│  ├─ MarksDAL.cs
│  ├─ NoticeDAL.cs
│  ├─ StudentDAL.cs
│  ├─ SubjectDAL.cs
│  └─ UserDAL.cs
├─ Database/
│  ├─ CollegeERP_DB.sql
│  └─ Upgrade_Add_StudentLogin.sql
├─ Filters/
│  ├─ ErpAuthorizeAttribute.cs
│  └─ SessionManager.cs
├─ Models/
│  ├─ Attendance.cs
│  ├─ CurrentUser.cs
│  ├─ DashboardViewModel.cs
│  ├─ Department.cs
│  ├─ Faculty.cs
│  ├─ LoginViewModel.cs
│  ├─ LookupHelper.cs
│  ├─ Mark.cs
│  ├─ Notice.cs
│  ├─ Student.cs
│  ├─ StudentPortalViewModels.cs
│  └─ Subject.cs
├─ Properties/
│  └─ AssemblyInfo.cs
├─ Content/
│  ├─ bootstrap-icons.min.css
│  ├─ bootstrap.min.css
│  ├─ site.css
│  └─ fonts/
├─ Scripts/
│  ├─ bootstrap.bundle.min.js
│  ├─ jquery-3.7.1.min.js
│  ├─ jquery.validate.min.js
│  └─ jquery.validate.unobtrusive.min.js
├─ App_Data/
└─ Views/
   ├─ _ViewStart.cshtml
   ├─ web.config
   ├─ Account/
   │  ├─ Login.cshtml
   │  └─ AccessDenied.cshtml
   ├─ Attendance/
   │  ├─ Index.cshtml
   │  └─ Mark.cshtml
   ├─ Dashboard/
   │  └─ Index.cshtml
   ├─ Faculty/
   │  ├─ Index.cshtml
   │  ├─ Form.cshtml
   │  └─ Delete.cshtml
   ├─ Home/
   │  └─ Error.cshtml
   ├─ Marks/
   │  ├─ Index.cshtml
   │  └─ Form.cshtml
   ├─ Notice/
   │  ├─ Index.cshtml
   │  ├─ Form.cshtml
   │  └─ Delete.cshtml
   ├─ Shared/
   │  ├─ _Layout.cshtml
   │  ├─ _LoginLayout.cshtml
   │  ├─ _Sidebar.cshtml
   │  ├─ _Topbar.cshtml
   │  ├─ _Alerts.cshtml
   │  └─ Error.cshtml
   ├─ Student/
   │  ├─ Index.cshtml
   │  ├─ Form.cshtml
   │  ├─ Details.cshtml
   │  └─ Delete.cshtml
   ├─ StudentPortal/
   │  ├─ Index.cshtml
   │  ├─ Attendance.cshtml
   │  ├─ Marks.cshtml
   │  └─ Notices.cshtml
   └─ Subject/
      ├─ Index.cshtml
      ├─ Form.cshtml
      └─ Delete.cshtml
```

## Purpose of important folders/files

| Folder / file | Purpose |
|---|---|
| `CERP.slnx` | Visual Studio solution file referencing the single `CERP.csproj` project. |
| `CERP.csproj` | Defines .NET Framework 4.8 web application target, MVC references, compile items, content files, and IIS Express settings. |
| `CERP.csproj.user` | Local Visual Studio/IIS Express user settings such as SSL port and debug start action. |
| `packages.config` | NuGet package manifest for MVC 5, Razor, WebPages, Web Infrastructure, and CodeDom compiler provider. |
| `Global.asax.cs` | Starts the application by registering areas, global filters, and routes. |
| `App_Start/RouteConfig.cs` | Defines the default `{controller}/{action}/{id}` MVC route. |
| `App_Start/FilterConfig.cs` | Registers the custom `ErpAuthorizeAttribute` globally and `HandleErrorAttribute`. |
| `Web.config` | Defines connection-string key, MVC 5 assembly, session timeout, custom errors, validation settings, and compiler configuration. |
| `Web.Debug.config`, `Web.Release.config` | Standard web config transforms; Release only removes `debug` from compilation. |
| `Controllers/` | MVC controllers implementing login, dashboards, student/faculty/subject CRUD, attendance, marks, notices, and student portal flows. |
| `Models/` | Entity classes, view models, validation annotations, current-user state, and lookup helpers. |
| `BLL/` | Business/service layer for authentication, password hashing, attendance date validation, and marks validation. |
| `DAL/` | ADO.NET data access layer containing SQL queries, mapping code, transactions, and `DataAccessException`. |
| `Filters/` | Custom authorization filter and session-based current-user manager. |
| `Database/` | SQL Server schema script and an upgrade script for student-login support. |
| `Views/` | Razor views for all screens, including shared layouts, navigation, alerts, and module pages. |
| `Content/` | Bootstrap CSS, Bootstrap Icons CSS, fonts, and custom application CSS. |
| `Scripts/` | jQuery, Bootstrap JavaScript bundle, and jQuery validation scripts. |
| `Properties/AssemblyInfo.cs` | Assembly metadata such as title, product, GUID, and version. |
| `App_Data/` | Empty application data folder; no local database file found. |
| `SyllabusMapping.md` | Existing project document mapping syllabus topics to code locations. |
| `bin/`, `obj/`, `packages/`, `.vs/` | Generated build/dependency/IDE folders present but excluded from source-level reporting. |

---

# 5. Implemented modules and features

| Module / Feature | What it does | Relevant controller, model, view, or file | Implementation status |
|---|---|---|---|
| Login / authentication | Login form posts to `Account/Login`; `AuthService.Authenticate` checks `Users`, verifies PBKDF2 hash, and stores `CurrentUser` in session. | `Controllers/AccountController.cs:10-74`; `BLL/AuthService.cs:15-44`; `BLL/PasswordHasher.cs:6-45`; `Filters/SessionManager.cs:10-37`; `Views/Account/Login.cshtml` | **Implemented** — code verified; runtime not tested |
| Session management | InProc 60-minute session stores `ERP_CURRENT_USER`; logout clears and abandons session. | `Filters/SessionManager.cs:8-37`; `Web.config:23` | **Implemented** — code/config verified |
| Role-based access | Global `ErpAuthorizeAttribute` redirects unauthenticated users and checks comma-separated `Roles`; controllers/actions restrict Admin/Faculty/Student. | `Filters/ErpAuthorizeAttribute.cs:10-67`; `App_Start/FilterConfig.cs:7-11`; controller `[ErpAuthorize]` attributes | **Implemented** — code verified |
| Access denied page | Shows a role-denied message and a role-appropriate back link. | `Controllers/AccountController.cs:64-67`; `Views/Account/AccessDenied.cshtml` | **Implemented** — simple view verified |
| Dashboard | Admin/Faculty dashboard loads student/faculty/subject/notice counts, attendance totals, and recent notices from DAL. | `Controllers/DashboardController.cs:7-21`; `DAL/DashboardDAL.cs:8-45`; `Views/Dashboard/Index.cshtml` | **Implemented** — code verified |
| Student dashboard | Student portal loads student profile, attendance summary, marks, and recent notices using session `StudentId`. | `Controllers/StudentPortalController.cs:20-51`; `Models/StudentPortalViewModels.cs:7-40`; `Views/StudentPortal/Index.cshtml` | **Implemented** — code verified |
| Student management | Admin can list/search/filter, view details, create, edit, and delete students; create/edit can optionally create a student login. | `Controllers/StudentController.cs:18-211`; `DAL/StudentDAL.cs`; `Models/Student.cs`; `Views/Student/*` | **Implemented** — code verified |
| Faculty management | Admin-only list/search, create, edit, and delete faculty; create/edit can optionally create a faculty login. | `Controllers/FacultyController.cs:11-249`; `DAL/FacultyDAL.cs`; `Models/Faculty.cs`; `Views/Faculty/*` | **Implemented** — code verified |
| Department management | Departments exist as a table and read-only `DepartmentDAL.GetAll()` used for dropdowns; no controller or CRUD views found. | `DAL/DepartmentDAL.cs:9-39`; `Models/Department.cs`; `Database/CollegeERP_DB.sql:27-33` | **Partially implemented** — schema and lookup only; no management module |
| Course / subject management | Admin can list/search, create, edit, delete subjects and assign faculty; faculty sees only assigned subjects. | `Controllers/SubjectController.cs:15-145`; `DAL/SubjectDAL.cs`; `Models/Subject.cs`; `Views/Subject/*` | **Implemented** — code verified |
| Attendance marking | Admin/faculty select subject and date, load department students, mark Present/Absent, and save transactionally with update-or-insert logic. | `Controllers/AttendanceController.cs:46-129`; `DAL/AttendanceDAL.cs:11-127`; `Views/Attendance/Mark.cshtml` | **Implemented** — code verified |
| Attendance records and summary | Lists records filtered by subject/date/student and shows present/total percentages; student portal has filtered own view. | `Controllers/AttendanceController.cs:18-44`; `Controllers/StudentPortalController.cs:53-82`; `DAL/AttendanceDAL.cs:129-222`; `Views/Attendance/Index.cshtml`; `Views/StudentPortal/Attendance.cshtml` | **Implemented** — code/DAL verified |
| Exams and results | Admin/faculty can create and edit marks with validation, list/search marks, and students see own marks; no exam master or delete action found. | `Controllers/MarksController.cs:18-150`; `BLL/MarksService.cs`; `DAL/MarksDAL.cs`; `Views/Marks/*`; `Views/StudentPortal/Marks.cshtml` | **Partially implemented** — marks/results only |
| Assignments | No controller, model, view, table, or script found. | Not found in `Controllers/`, `Models/`, `Views/`, `Database/` | **Not found** |
| Timetable | No timetable module, table, or view found; timetable appears only as text inside a sample notice. | `Database/CollegeERP_DB.sql:308-310` mentions a timetable in notice text only | **Not found** |
| Notices / announcements | Admin can publish/edit/delete notices; faculty and students can read notices; dashboard/student portal show recent notices. | `Controllers/NoticeController.cs:9-136`; `DAL/NoticeDAL.cs`; `Models/Notice.cs`; `Views/Notice/*`; `Views/StudentPortal/Notices.cshtml` | **Implemented** — code verified |
| Search | Search/filter parameters exist for students, faculty, subjects, attendance, and marks and are passed into parameterized SQL. | `Controllers/StudentController.cs:19-41`; `Controllers/FacultyController.cs:18-37`; `Controllers/SubjectController.cs:16-40`; `DAL/*DAL.cs` | **Implemented** — code verified |
| Reports | No exportable reports module found; however summary tables and progress percentages are rendered. | `Views/Attendance/Index.cshtml:97-147`; `Views/Dashboard/Index.cshtml:71-100`; `Views/StudentPortal/Index.cshtml:59-112` | **Partially implemented** — summaries only; no formal report/export |
| Validation | Data Annotations plus server-side duplicate/range/date checks; client validation scripts included; POST actions use anti-forgery tokens. | `Models/*.cs`; `Controllers/StudentController.cs:213-310`; `BLL/MarksService.cs`; `BLL/AttendanceService.cs`; `Web.config:13-14`; `Views/Shared/_Layout.cshtml:29-30` | **Implemented** — code/config verified |
| Exception handling | `SqlException` is translated to `DataAccessException`; controllers set `TempData["Error"]` and render alerts. | `DAL/DataAccessException.cs`; `DAL/*DAL.cs`; `Views/Shared/_Alerts.cshtml` | **Implemented** — code verified |
| Password hashing | PBKDF2-SHA256 with salt and 10,000 iterations is implemented in `PasswordHasher`. | `BLL/PasswordHasher.cs:6-45` | **Implemented** — code verified |
| `StudentAccountController` | Duplicate login wrapper that redirects to `Account/Login`; no dedicated views found. | `Controllers/StudentAccountController.cs:9-71` | **Present but not primary** — no dedicated view found |
| Stored procedures / views / triggers | None found in SQL scripts. | `Database/CollegeERP_DB.sql`, `Database/Upgrade_Add_StudentLogin.sql` | **Not found** |
| Automated tests | No test project or test class found. | No `*Test*.cs` files found | **Not found** |

---

# 6. Application flow

## Startup and routing

1. `Global.asax.cs:12-17` calls `AreaRegistration.RegisterAllAreas()`, `FilterConfig.RegisterGlobalFilters()`, and `RouteConfig.RegisterRoutes()`.
2. `App_Start/RouteConfig.cs:16-20` defines the default route:
   - URL pattern: `{controller}/{action}/{id}`
   - Defaults: `controller = Home`, `action = Index`, `id = optional`
3. `App_Start/FilterConfig.cs:7-11` registers a global `ErpAuthorizeAttribute` and `HandleErrorAttribute`.
4. `Web.config:24` sets `customErrors mode="RemoteOnly"` with `defaultRedirect="~/Home/Error"`.

## Opening the application

1. Opening `/` routes to `Home/Index` — `App_Start/RouteConfig.cs:19`.
2. `HomeController.Index` checks `SessionManager.Current` — `Controllers/HomeController.cs:8-15`.
   - No session → `Account/Login`
   - Student session → `StudentPortal/Index`
   - Admin/Faculty session → `Dashboard/Index`
3. There is no `Views/Home/Index.cshtml`; `Home/Index` is a redirect-only action.

## Login flow

1. `Account/Login` GET renders `Views/Account/Login.cshtml` with `LoginViewModel` — `Controllers/AccountController.cs:13-21`.
2. POST `Account/Login`:
   - validates anti-forgery token and model — `Controllers/AccountController.cs:23-29`
   - calls `AuthService.Authenticate` — line 33
   - verifies username, active flag, password hash, allowed role, and student-link requirement — `BLL/AuthService.cs:15-44`
   - signs in via `SessionManager.SignIn` — `Controllers/AccountController.cs:40`
   - honors local `ReturnUrl` or redirects by role — lines 42-47, 69-74
3. `StudentAccountController.Login` does not have its own view; it redirects to `Account/Login` — `Controllers/StudentAccountController.cs:12-18`.
4. Logout is POST-only from the topbar form — `Views/Shared/_Topbar.cshtml:32-38`; handled by `Account/Logout` — `Controllers/AccountController.cs:56-62`.

## Admin flow

1. `Dashboard/Index` loads counts and recent notices — `Controllers/DashboardController.cs:10-20`.
2. Sidebar links — `Views/Shared/_Sidebar.cshtml:53-90`:
   - `Student/Index` — student list with search/department/semester filters
   - `Student/Create`, `Student/Edit/{id}`, `Student/Delete/{id}`, `Student/Details/{id}`
   - `Faculty/Index`, `Faculty/Create`, `Faculty/Edit/{id}`, `Faculty/Delete/{id}`
   - `Subject/Index`, `Subject/Create`, `Subject/Edit/{id}`, `Subject/Delete/{id}`
   - `Attendance/Index`, `Attendance/Mark`
   - `Marks/Index`, `Marks/Create`
   - `Notice/Index`, `Notice/Create`, `Notice/Edit/{id}`, `Notice/Delete/{id}`
3. Successful create/edit/delete actions set `TempData["Success"]`; failures set `TempData["Error"]`; both are rendered by `Views/Shared/_Alerts.cshtml`.

## Faculty flow

1. Faculty dashboard uses the same `Dashboard/Index` view — `Controllers/DashboardController.cs:7`.
2. `Student/AssignedStudents` lists students assigned by faculty-owned subjects — `Controllers/StudentController.cs:44-67`; `DAL/StudentDAL.cs:19-29`.
3. `Subject/Index` filters subjects by `current.FacultyId` — `Controllers/SubjectController.cs:15-33`.
4. `Attendance/Mark` and `Attendance/Index` restrict faculty to assigned subjects — `Controllers/AttendanceController.cs:18-44,46-138`.
5. `Marks/Index`, `Marks/Create`, and `Marks/Edit` include faculty ownership checks — `Controllers/MarksController.cs:18-150`; `DAL/MarksDAL.cs:142-164`.
6. Faculty can read notices but cannot create/edit/delete them — `Controllers/NoticeController.cs:9-43`.

## Student flow

1. `StudentPortal/Index` loads the logged-in student’s profile, attendance summary, marks, and four recent notices — `Controllers/StudentPortalController.cs:20-51`.
2. `StudentPortal/Attendance` filters the student’s own records by subject and date — lines 53-82.
3. `StudentPortal/Marks` loads the student’s marks — lines 84-103.
4. `StudentPortal/Notices` loads all notices — lines 105-124.
5. All student actions use `CurrentStudentId()` from session — lines 135-139.

## Flow not verified without running

The following cannot be confirmed by static inspection: actual browser rendering, successful login against a live database, redirect behavior with real roles, form submission results, validation message display, session expiry behavior, database constraint enforcement, error page behavior, and concurrency behavior.

---

# 7. Database design

## Database identity

| Item | Finding | Evidence |
|---|---|---|
| Database technology | Microsoft SQL Server | `Database/CollegeERP_DB.sql:2-4`; `Web.config:8` provider `System.Data.SqlClient` — full value redacted |
| Database name | `CollegeERP_DB` | `Database/CollegeERP_DB.sql:10-20`; `Web.config` connection key `CollegeERP_DB` |
| Connection-string key | `CollegeERP_DB` — value redacted | `Web.config:8`; `DAL/DbHelper.cs:10-20` |
| Schema script | Creates/drops database, tables, constraints, indexes, sample data, and identity reseeding | `Database/CollegeERP_DB.sql` |
| Upgrade script | Adds student-login support if missing | `Database/Upgrade_Add_StudentLogin.sql:4-55` |
| Live database | Not connected or modified | Static inspection only |

## Table list and purpose

| Table | Purpose | Key columns / constraints | Evidence |
|---|---|---|---|
| `dbo.Departments` | Academic departments used by faculty, students, and subjects. | PK `DepartmentId`; unique `DepartmentName`. | `CollegeERP_DB.sql:27-33` |
| `dbo.Faculty` | Teaching staff records. | PK `FacultyId`; unique `Email`; FK `DepartmentId` → `Departments`; `IsActive` default 1. | `CollegeERP_DB.sql:36-47` |
| `dbo.Users` | Login accounts for Admin/Faculty/Student with hashed password storage. | PK `UserId`; unique `Username`; `Role` check `Admin/Faculty/Student`; FKs to `Faculty` and `Students`; filtered unique indexes for `FacultyId` and `StudentId`. | `CollegeERP_DB.sql:50-67,89-90,158-159` |
| `dbo.Students` | Student master records and enrollment data. | PK `StudentId`; unique `EnrollmentNumber`, `Email`; `Semester` check 1–8; FK `DepartmentId` → `Departments`. | `CollegeERP_DB.sql:70-86` |
| `dbo.Subjects` | Subjects/courses with department, semester, and assigned faculty. | PK `SubjectId`; unique `SubjectCode`; semester check 1–8; FKs to `Departments` and `Faculty`. | `CollegeERP_DB.sql:93-106` |
| `dbo.Attendance` | Daily Present/Absent records. | PK `AttendanceId`; unique (`StudentId`, `SubjectId`, `AttendanceDate`); status check `Present/Absent`; FKs to `Students`, `Subjects`, `Users`. | `CollegeERP_DB.sql:109-124` |
| `dbo.Marks` | One marks record per student/subject. | PK `MarkId`; unique (`StudentId`, `SubjectId`); check `MaximumMarks > 0`, `ObtainedMarks >= 0`, `ObtainedMarks <= MaximumMarks`; FKs to `Students`, `Subjects`, `Users`. | `CollegeERP_DB.sql:127-142` |
| `dbo.Notices` | College announcements. | PK `NoticeId`; FK `CreatedByUserId` → `Users`; published date and description. | `CollegeERP_DB.sql:145-155` |

## Relationships

| Relationship | Type / behavior | Evidence |
|---|---|---|
| `Departments` → `Faculty` | One department has many faculty records via `Faculty.DepartmentId`. | `CollegeERP_DB.sql:42,46` |
| `Departments` → `Students` | One department has many students via `Students.DepartmentId`. | `CollegeERP_DB.sql:77,85` |
| `Departments` → `Subjects` | One department has many subjects via `Subjects.DepartmentId`. | `CollegeERP_DB.sql:98,104` |
| `Faculty` → `Subjects` | Faculty may be assigned to subjects; `ON DELETE SET NULL`. | `CollegeERP_DB.sql:100,105` |
| `Faculty` → `Users` | Optional one-to-one-style login link via `Users.FacultyId`; filtered unique index `UQ_Users_Faculty`. | `CollegeERP_DB.sql:59,66,159` |
| `Students` → `Users` | Optional student login link via `Users.StudentId`; filtered unique index `UQ_Users_Student`; FK `ON DELETE NO ACTION`. | `CollegeERP_DB.sql:60,89-90,158` |
| `Students` → `Attendance` | One student has many attendance records; `ON DELETE CASCADE`. | `CollegeERP_DB.sql:112,121` |
| `Subjects` → `Attendance` | One subject has many attendance records; `ON DELETE CASCADE`. | `CollegeERP_DB.sql:113,122` |
| `Users` → `Attendance` | `MarkedByUserId` is optional; `ON DELETE SET NULL`. | `CollegeERP_DB.sql:116,123` |
| `Students` → `Marks` | One student has many marks records; `ON DELETE CASCADE`. | `CollegeERP_DB.sql:130,139` |
| `Subjects` → `Marks` | One subject has many marks records; `ON DELETE CASCADE`. | `CollegeERP_DB.sql:131,140` |
| `Users` → `Marks` | `UpdatedByUserId` is optional; `ON DELETE SET NULL`. | `CollegeERP_DB.sql:134,141` |
| `Users` → `Notices` | Notice creator is required via `CreatedByUserId`. | `CollegeERP_DB.sql:151,154` |

## Important constraints and indexes

- Unique constraints: department name, faculty email, username, enrollment number, student email, subject code, attendance per student/subject/date, marks per student/subject — `CollegeERP_DB.sql:32,45,64,82-83,102,119,137`.
- Check constraints: user role, semester range, attendance status, marks range — `CollegeERP_DB.sql:65,84,103,120,138`.
- Filtered unique indexes prevent duplicate non-null faculty/student login links — `CollegeERP_DB.sql:158-159`.
- Additional indexes support department/semester/subject/date/notice sorting — `CollegeERP_DB.sql:160-167`.
- **Stored procedures, views, and triggers: Not found** in `Database/CollegeERP_DB.sql` or `Database/Upgrade_Add_StudentLogin.sql`.
- The schema uses department matching as “enrollment”: `DAL/StudentDAL.cs:77-83` and `DAL/StudentDAL.cs:105-112` determine subject eligibility by matching `Student.DepartmentId` to `Subject.DepartmentId`; no explicit enrollment table exists.
- The SQL script contains seed data and credential-related values; those values are intentionally not reproduced here.

---

# 8. Report-ready aim, objectives, and scope

## 1.1 Aim of the Project

The aim of the College ERP System is to provide a centralized web-based platform for managing essential academic administration activities such as student records, faculty records, subjects, attendance, examination marks, and college notices. The system is intended to support role-based access for administrators, faculty members, and students through a single interface. It focuses on replacing scattered manual records with consistent database-backed screens and summaries.

## 1.2 Objectives

- To design a traditional ASP.NET MVC 5 application using .NET Framework 4.8 and C#.
- To implement role-based login using hashed passwords and session-based user state.
- To maintain student, faculty, and subject records with database-backed create, edit, view, and delete operations where implemented.
- To record attendance by subject and date and display subject-wise attendance percentages.
- To enter, update, and display examination marks for students by subject.
- To publish and view college notices and provide role-specific dashboards.

## 1.3 Scope of the Project

The system is intended for three user types: Admin, Faculty, and Student. Implemented functionality includes login, role checks, dashboards, student management, faculty management, subject management, attendance marking and summaries, marks entry and viewing, notices, search/filter screens, validation, and ADO.NET-based SQL Server data access. The implemented scope does **not** include assignments, timetable management, department CRUD screens, formal report generation/export, or an explicit student-subject enrollment table; runtime behavior was not tested and the live database state was not verified.

---

# 9. Chapter 3 screenshot checklist

All rows below are based on existing views. “Connected in code” means the controller/view calls DAL or service code; it does **not** mean runtime was tested.

| Figure | Page name | URL / controller-action | What should be visible | View exists? | Data status |
|---|---|---|---|---|---|
| Figure 3.1 | Login page | `/Account/Login` | Sign-in form, username and password fields, validation, login button, login-layout branding | **Yes** — `Views/Account/Login.cshtml` | Connected in code to `AuthService`/`UserDAL`; runtime not tested |
| Figure 3.2 | Admin/Faculty dashboard | `/Dashboard/Index` | Count cards, attendance overview, quick actions, recent notices | **Yes** — `Views/Dashboard/Index.cshtml` | Connected in code to `DashboardDAL`; runtime not tested |
| Figure 3.3 | Student list | `/Student/Index` | Search/filter bar and student records table with action buttons | **Yes** — `Views/Student/Index.cshtml` | Connected in code to `StudentDAL`; runtime not tested |
| Figure 3.4 | Add/Edit student form | `/Student/Create` or `/Student/Edit/{id}` | Basic, academic, and optional login fields with validation messages | **Yes** — `Views/Student/Form.cshtml` | Connected in code to `StudentDAL` POST actions |
| Figure 3.5 | Student details | `/Student/Details/{id}` | Student profile grid with enrollment, contact, department, semester, status | **Yes** — `Views/Student/Details.cshtml` | Connected in code to `StudentDAL.GetById` |
| Figure 3.6 | Delete student confirmation | `/Student/Delete/{id}` | Confirmation card and POST delete button | **Yes** — `Views/Student/Delete.cshtml` | Connected in code to `StudentDAL.Delete` |
| Figure 3.7 | Faculty list | `/Faculty/Index` | Faculty search/filter and records table with login username and status | **Yes** — `Views/Faculty/Index.cshtml` | Connected in code to `FacultyDAL`; runtime not tested |
| Figure 3.8 | Add/Edit faculty form | `/Faculty/Create` or `/Faculty/Edit/{id}` | Faculty fields, department dropdown, optional login fields | **Yes** — `Views/Faculty/Form.cshtml` | Connected in code to `FacultyDAL` POST actions |
| Figure 3.9 | Subject list | `/Subject/Index` | Subject records with code, department, semester, assigned faculty, actions | **Yes** — `Views/Subject/Index.cshtml` | Connected in code to `SubjectDAL`; runtime not tested |
| Figure 3.10 | Add/Edit subject form | `/Subject/Create` or `/Subject/Edit/{id}` | Subject code/name, department, semester, faculty assignment dropdown | **Yes** — `Views/Subject/Form.cshtml` | Connected in code to `SubjectDAL` POST actions |
| Figure 3.11 | Attendance records | `/Attendance/Index` | Filters, attendance records table, percentage progress, summary table | **Yes** — `Views/Attendance/Index.cshtml` | Connected in code to `AttendanceDAL`; runtime not tested |
| Figure 3.12 | Mark attendance | `/Attendance/Mark?subjectId={id}&attendanceDate={date}` | Subject/date selector and Present/Absent radio buttons | **Yes** — `Views/Attendance/Mark.cshtml` | Connected in code to `AttendanceDAL.GetEnrolledStudents/Save` |
| Figure 3.13 | Examination marks list | `/Marks/Index` | Marks records with obtained/maximum, percentage, edit action | **Yes** — `Views/Marks/Index.cshtml` | Connected in code to `MarksDAL`; runtime not tested |
| Figure 3.14 | Enter/Edit marks form | `/Marks/Create` or `/Marks/Edit/{id}` | Student/subject dropdowns, maximum/obtained marks fields, validation | **Yes** — `Views/Marks/Form.cshtml` | Connected in code to `MarksDAL` POST actions |
| Figure 3.15 | College notices | `/Notice/Index` | Notice cards with title, description, date, creator, admin actions if applicable | **Yes** — `Views/Notice/Index.cshtml` | Connected in code to `NoticeDAL`; runtime not tested |
| Figure 3.16 | Publish/Edit notice form | `/Notice/Create` or `/Notice/Edit/{id}` | Title, published date, description textarea, submit button | **Yes** — `Views/Notice/Form.cshtml` | Connected in code to `NoticeDAL` POST actions |
| Figure 3.17 | Student portal dashboard | `/StudentPortal/Index` | Enrollment number, attendance percentage, average marks, notices, subject attendance | **Yes** — `Views/StudentPortal/Index.cshtml` | Connected in code to student DAL services; runtime not tested |
| Figure 3.18 | Student attendance | `/StudentPortal/Attendance` | Own attendance records and summary with filters | **Yes** — `Views/StudentPortal/Attendance.cshtml` | Connected in code to `AttendanceDAL`; runtime not tested |
| Figure 3.19 | Student marks | `/StudentPortal/Marks` | Subject-wise marks and percentage progress | **Yes** — `Views/StudentPortal/Marks.cshtml` | Connected in code to `MarksDAL`; runtime not tested |
| Figure 3.20 | Student notices | `/StudentPortal/Notices` | Notice cards for students | **Yes** — `Views/StudentPortal/Notices.cshtml` | Connected in code to `NoticeDAL`; runtime not tested |
| Optional | Access denied | `/Account/AccessDenied` | Role-denied message and back-to-dashboard link | **Yes** — `Views/Account/AccessDenied.cshtml` | No database data; uses session role only |

Do not capture screenshots from `Home/Index`; no corresponding view exists because it is redirect-only.

---

# 10. Chapter 4 code excerpts

The following excerpts are taken directly from project files. No password values, password hashes, seeded credentials, or connection-string values are included.

## Listing 1 — Student model with validation

**File:** `C:\Users\kaushal\source\repos\CERP\Models\Student.cs`  
**Lines:** 1–42  
**Purpose:** Defines the main student entity and demonstrates Data Annotations used for required fields, email/phone validation, string limits, enrollment display labels, and semester range.

```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace CERP.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Enrollment number is required.")]
        [StringLength(50)]
        [Display(Name = "Enrollment Number")]
        public string EnrollmentNumber { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
        public int Semester { get; set; }

        [Required(ErrorMessage = "Admission date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Admission Date")]
        public DateTime AdmissionDate { get; set; }
```

## Listing 2 — Login POST action

**File:** `C:\Users\kaushal\source\repos\CERP\Controllers\AccountController.cs`  
**Lines:** 23–54  
**Purpose:** Handles the login form submission, validates the model and anti-forgery token, calls the authentication service, stores the session user, and redirects by role or local return URL.

```csharp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (SessionManager.Current != null) return RedirectAfterLogin(SessionManager.Current);

            if (!ModelState.IsValid) return View(model);

            try
            {
                var result = new AuthService().Authenticate(model.UserName, model.Password);
                if (!result.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, result.ErrorMessage);
                    return View(model);
                }

                SessionManager.SignIn(result.User);

                if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectAfterLogin(result.User);
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }
```

## Listing 3 — Create student action

**File:** `C:\Users\kaushal\source\repos\CERP\Controllers\StudentController.cs`  
**Lines:** 98–119  
**Purpose:** Admin-only POST action that performs custom validation, inserts the student through `StudentDAL`, sets a success message, and returns validation errors when data access fails.

```csharp
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Create(StudentFormViewModel model)
        {
            Validate(model, null);
            ValidateLogin(model, null);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Add Student", "Save Student"));

            try
            {
                _students.Insert(model.Student);
                TempData["Success"] = "Student added successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Add Student", "Save Student"));
            }
        }
```

## Listing 4 — Delete student action

**File:** `C:\Users\kaushal\source\repos\CERP\Controllers\StudentController.cs`  
**Lines:** 195–211  
**Purpose:** Admin-only confirmed delete action that calls `StudentDAL.Delete`, reports success or error through `TempData`, and redirects to the student list.

```csharp
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                if (!_students.Delete(id)) return HttpNotFound();
                TempData["Success"] = "Student deleted successfully.";
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
```

## Listing 5 — ADO.NET connection and parameter helper

**File:** `C:\Users\kaushal\source\repos\CERP\DAL\DbHelper.cs`  
**Lines:** 1–32  
**Purpose:** Centralizes creation of SQL Server connections from the configured connection-string key and provides helpers for null-safe parameters and binary password fields. The actual connection-string value is not shown.

```csharp
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CERP.DAL
{
    public static class DbHelper
    {
        private static readonly string ConnectionStringName = "CollegeERP_DB";

        public static SqlConnection CreateConnection()
        {
            var setting = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new DataAccessException("Database connection string 'CollegeERP_DB' is not configured.");
            }

            return new SqlConnection(setting.ConnectionString);
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter Binary(string name, byte[] value, int size)
        {
            return new SqlParameter(name, SqlDbType.VarBinary, size) { Value = (object)value ?? DBNull.Value };
        }
    }
}
```

## Listing 6 — Transactional ADO.NET insert

**File:** `C:\Users\kaushal\source\repos\CERP\DAL\StudentDAL.cs`  
**Lines:** 130–153  
**Purpose:** Inserts a student using `SqlConnection`, `SqlCommand`, `SqlTransaction`, `SCOPE_IDENTITY()`, and parameterized values, then optionally creates a linked login before committing.

```csharp
        public int Insert(Student student)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    int studentId;
                    using (var cmd = new SqlCommand(@"INSERT INTO dbo.Students
                             (EnrollmentNumber, FullName, Email, Phone, DepartmentId, Semester, AdmissionDate, IsActive)
                             VALUES (@EnrollmentNumber, @FullName, @Email, @Phone, @DepartmentId, @Semester, @AdmissionDate, 1);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);", con, transaction))
                    {
                        AddStudentParameters(cmd, student);
                        studentId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    CreateLoginIfRequested(con, transaction, student, studentId);
                    transaction.Commit();
                    return studentId;
                }
            }
```

## Listing 7 — Razor student form

**File:** `C:\Users\kaushal\source\repos\CERP\Views\Student\Form.cshtml`  
**Lines:** 16–38  
**Purpose:** Strongly typed Razor form using HTML helpers, anti-forgery token, validation summary, text boxes, and validation messages for basic student fields.

```html
@using (Html.BeginForm(formAction, "Student", formAction == "Edit" ? (object)new { id = Model.Student.StudentId } : null, FormMethod.Post, new { @class = "card-soft form-card" }))
{
    @Html.AntiForgeryToken()
    <div class="card-body">
        @Html.ValidationSummary(true, "", new { @class = "alert alert-danger py-2" })
        @Html.HiddenFor(m => m.Student.StudentId)
        @Html.HiddenFor(m => m.Student.UserId)

        <p class="form-section-title">Basic information</p>
        <div class="row g-3">
            <div class="col-md-6">
                @Html.LabelFor(m => m.Student.EnrollmentNumber, new { @class = "form-label" })
                @Html.TextBoxFor(m => m.Student.EnrollmentNumber, new { @class = "form-control", placeholder = "e.g. 2026CSE001" })
                @Html.ValidationMessageFor(m => m.Student.EnrollmentNumber)
            </div>
            <div class="col-md-6">
                @Html.LabelFor(m => m.Student.FullName, new { @class = "form-label" })
                @Html.TextBoxFor(m => m.Student.FullName, new { @class = "form-control", placeholder = "Student full name" })
                @Html.ValidationMessageFor(m => m.Student.FullName)
            </div>
            <div class="col-md-6">
                @Html.LabelFor(m => m.Student.Email, new { @class = "form-label" })
                @Html.TextBoxFor(m => m.Student.Email, new { @class = "form-control", placeholder = "student@college.edu" })
                @Html.ValidationMessageFor(m => m.Student.Email)
            </div>
```

## Listing 8 — SQL schema excerpt

**File:** `C:\Users\kaushal\source\repos\CERP\Database\CollegeERP_DB.sql`  
**Lines:** 27–67  
**Purpose:** Shows representative table definitions with primary keys, unique constraints, defaults, role check constraint, and the faculty foreign key. No sample-data rows or credential values are included.

```sql
CREATE TABLE dbo.Departments
(
    DepartmentId   INT IDENTITY(1,1) NOT NULL,
    DepartmentName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Departments PRIMARY KEY (DepartmentId),
    CONSTRAINT UQ_Departments_Name UNIQUE (DepartmentName)
);
GO

CREATE TABLE dbo.Faculty
(
    FacultyId    INT IDENTITY(1,1) NOT NULL,
    FacultyName  NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL,
    Phone        NVARCHAR(20) NOT NULL,
    DepartmentId INT NOT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Faculty_IsActive DEFAULT (1),
    CONSTRAINT PK_Faculty PRIMARY KEY (FacultyId),
    CONSTRAINT UQ_Faculty_Email UNIQUE (Email),
    CONSTRAINT FK_Faculty_Department FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments (DepartmentId)
);
GO

CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL,
    Username     NVARCHAR(50) NOT NULL,
    PasswordHash VARBINARY(32) NOT NULL,
    PasswordSalt VARBINARY(16) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(20) NOT NULL,
    Email        NVARCHAR(150) NULL,
    FacultyId    INT NULL,
    StudentId    INT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedOn    DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Faculty', N'Student')),
    CONSTRAINT FK_Users_Faculty FOREIGN KEY (FacultyId) REFERENCES dbo.Faculty (FacultyId) ON DELETE SET NULL
);
GO
```

---

# 11. Limitations and items needing confirmation

## Incomplete or missing features

- **Assignments:** Not found in models, controllers, views, or SQL schema.
- **Timetable:** Not found as a module or table; only mentioned in sample notice text at `Database/CollegeERP_DB.sql:308-310`.
- **Department management:** Only read-only lookup exists in `DAL/DepartmentDAL.cs`; no `DepartmentController`, CRUD views, or insert/update/delete SQL found.
- **Formal reports/export:** Not found; only summary/progress tables exist in attendance, dashboard, and student portal views.
- **Examination management:** Only marks storage and display exist; there is no exam master table, exam scheduling, or grading module.
- **Student-subject enrollment:** No explicit enrollment table; subject eligibility is inferred by matching department IDs in `DAL/StudentDAL.cs:77-83,105-112`.
- **StudentAccountController:** Present but redundant; it redirects to `Account/Login` and has no dedicated views.
- **Tests:** No test project or test classes found.

## UI present but backend/database connection not runtime-verified

- All module views are backed by controller/DAL code, but runtime rendering and actual database results were not tested.
- Delete confirmation views exist and call POST delete actions, but live deletion behavior was not executed.
- Login, filtering, and role redirects are implemented in code but not verified against a running server/live database.

## Database details that could not be verified

- No live database was connected; actual deployed tables, constraints, and sample data are unknown.
- `Database/CollegeERP_DB.sql` contains a full schema and sample data, but the script was not executed.
- `Database/Upgrade_Add_StudentLogin.sql` was not executed.
- Credential-related seed values and the full connection-string value are intentionally redacted from this report.

## Runtime behavior not confirmed through static inspection

- Whether the application builds without errors.
- Whether MVC routing resolves all links correctly at runtime.
- Whether model binding populates nested lists such as `Students[i].IsPresent` correctly in `Attendance/Mark`.
- Whether validation messages, TempData alerts, and anti-forgery tokens behave as expected in a browser.
- Whether session timeout and logout behave as expected in a deployed environment.
- Whether SQL constraints and cascades behave as intended with live data.
- Whether error handling works correctly in local vs remote `customErrors` modes.

## Information that must be provided manually

- Candidate name(s) for the title page.
- MU enrolment number(s) for the title page.
- Any faculty guide/internal submission details required by the college format.
- Confirmation of screenshots to be captured and which role credentials should be used for each screenshot.
- Confirmation of the exact IDE/Visual Studio version used by the student, since project files prove Visual Studio tooling but not a specific version.
- Confirmation of whether the intended report should describe unimplemented features as “future scope” rather than completed modules.

## Stale documentation references

`CERP.csproj:189-191` lists `README.md`, `LOGIN_FIX_README.md`, and `STUDENT_UPDATE_ENROLLMENT_FIX.md`, but those files were not found in the workspace. The only Markdown documentation found was `SyllabusMapping.md`.

---

# 12. Final Project Report Source

Use this as the condensed, copyable source for ChatGPT when generating the final DOCX.

```text
TITLE OF THE REPORT: College ERP System
PROJECT TYPE: MINI PROJECT
SUBJECT: .NET Technologies (01CE1523)
COURSE: B.Tech — Computer Engineering
UNIVERSITY: Marwadi University, Rajkot
REPORT MONTH/YEAR: November, 2026
SUBMITTED BY: [Candidate name(s) and MU enrolment number(s) to be provided manually]

VERIFIED PROJECT IDENTITY:
- Project/assembly name: CERP
- Exact title evidenced in: Views/Shared/_Layout.cshtml:6; Database/CollegeERP_DB.sql:2; SyllabusMapping.md:3
- Solution file: CERP.slnx
- Project file: CERP.csproj

VERIFIED TECH STACK:
- Language: C#
- Framework: .NET Framework 4.8
- Web framework: Traditional ASP.NET MVC 5.2.9 on System.Web
- Razor engine: Microsoft.AspNet.Razor 3.2.9
- Architecture: MVC with Controllers, Models, Views, BLL services, DAL repositories, custom authorization filter
- Front end: Razor/HTML, custom CSS (Content/site.css), Bootstrap 5.3.3, Bootstrap Icons, jQuery 3.7.1, jQuery Validation/Unobtrusive
- Data access: ADO.NET with SqlConnection, SqlCommand, SqlDataReader, SqlTransaction, SqlParameter
- Database: Microsoft SQL Server, database name CollegeERP_DB
- Connection string key: CollegeERP_DB (value redacted)
- IDE/tooling: Visual Studio web application, IIS Express, NuGet packages.config
- Version control: Not found; no .git directory
- Not present: ASP.NET Core, Entity Framework, ASP.NET Web Forms, BundleConfig

AIM:
The aim of the College ERP System is to provide a centralized web-based platform for managing essential academic administration activities such as student records, faculty records, subjects, attendance, examination marks, and college notices. The system is intended to support role-based access for administrators, faculty members, and students through a single interface. It focuses on replacing scattered manual records with consistent database-backed screens and summaries.

OBJECTIVES:
1. To design a traditional ASP.NET MVC 5 application using .NET Framework 4.8 and C#.
2. To implement role-based login using hashed passwords and session-based user state.
3. To maintain student, faculty, and subject records with database-backed create, edit, view, and delete operations where implemented.
4. To record attendance by subject and date and display subject-wise attendance percentages.
5. To enter, update, and display examination marks for students by subject.
6. To publish and view college notices and provide role-specific dashboards.

SCOPE:
Intended users are Admin, Faculty, and Student. Implemented modules are login/authentication, role checks, admin/faculty/student dashboards, student management, faculty management, subject management, attendance marking and summaries, marks entry/viewing, notices, search/filter screens, validation, exception handling, password hashing, and ADO.NET SQL Server data access. Limitations: no assignments module, no timetable module, no department CRUD, no explicit enrollment table, no formal report export, no runtime verification, no live database verification.

ROLES AND FLOW:
- Default route: {controller}/{action}/{id}, Home/Index
- Home/Index redirects to Login, StudentPortal/Index, or Dashboard/Index based on session
- Account/Login uses AuthService, PasswordHasher, UserDAL, and SessionManager
- Admin: Dashboard, Student CRUD, Faculty CRUD, Subject CRUD, Attendance, Marks, Notices
- Faculty: Dashboard, AssignedStudents, assigned Subjects, Attendance, Marks, read Notices
- Student: StudentPortal Dashboard, My Attendance, My Marks, Notices
- Global authorization: Filters/ErpAuthorizeAttribute.cs registered in App_Start/FilterConfig.cs

DATABASE:
- Name: CollegeERP_DB
- Tables: Departments, Faculty, Users, Students, Subjects, Attendance, Marks, Notices
- Relationships: Departments have Faculty/Students/Subjects; Users link to Faculty/Students; Attendance and Marks link to Students/Subjects/Users; Notices link to Users
- Constraints: primary keys, unique constraints, role check, semester checks, attendance status check, marks range check, unique attendance per student/subject/date, unique marks per student/subject
- Stored procedures/views/triggers: Not found
- Schema evidence: Database/CollegeERP_DB.sql
- Upgrade evidence: Database/Upgrade_Add_StudentLogin.sql

KEY FILES FOR CHAPTER 4:
1. Models/Student.cs — model and validation
2. Controllers/AccountController.cs — login POST
3. Controllers/StudentController.cs — create and delete actions
4. DAL/DbHelper.cs — ADO.NET connection/parameter helper
5. DAL/StudentDAL.cs — transactional insert
6. Views/Student/Form.cshtml — Razor form
7. Database/CollegeERP_DB.sql — SQL table definitions

SCREENSHOT PAGES:
Login, Dashboard, Student list, Student form, Student details, Faculty list, Faculty form, Subject list, Subject form, Attendance records, Mark attendance, Marks list, Marks form, Notices list, Notice form, Student portal dashboard, My attendance, My marks, College notices, optional Access denied.

STATUS LABELS:
- Runtime: Not tested
- Live database: Not modified or connected
- Files: Not changed during inspection; `proejct.md` created afterward to save this report
- Git history: Not found
```

---

**Files changed during inspection:** No. `proejct.md` was created afterward to save this report.  
**Database modified:** No.  
**Application run:** No — static inspection only.
