# SchoolApp – ADO.NET Full-Stack (ASP.NET Core Web API + AngularJS)

Teachers manage **Courses** (full CRUD); Students can only read. JWT auth, BCrypt password hashes,
raw ADO.NET data access, xUnit + Moq backend tests, Jasmine + Karma frontend tests.

## Folder layout
```
SchoolApp/
├─ sql/schema.sql                 # run in SSMS
├─ SchoolApi/                     # ASP.NET Core Web API (net8.0)
│  ├─ Controllers/                # AuthController, CoursesController
│  ├─ Data/                       # ICourseRepository + CourseRepository (ADO.NET), IUserRepository + UserRepository
│  ├─ Services/TokenService.cs    # JWT creation
│  ├─ Models/Models.cs
│  └─ wwwroot/                    # AngularJS frontend (served by the same IIS Express site)
├─ SchoolApi.Tests/               # xUnit + Moq
└─ Frontend.Tests/                # Jasmine + Karma
```

## 1. Database (SSMS)
Open `sql/schema.sql` in SQL Server Management Studio and run it (connect to `(localdb)\MSSQLLocalDB` or your instance).
If your server differs, edit `ConnectionStrings:SchoolDb` in `SchoolApi/appsettings.json`.

## 2. Create the solution (Visual Studio Community)
```
cd SchoolApp
dotnet new sln -n SchoolApp
dotnet sln add SchoolApi/SchoolApi.csproj SchoolApi.Tests/SchoolApi.Tests.csproj
```
Open `SchoolApp.sln` in Visual Studio.

## 3. Run on IIS Express
Set **SchoolApi** as startup project, choose the **IIS Express** profile, press F5.
Browser opens `http://localhost:5000/index.html`. Register a Teacher and a Student, then log in with each.

## 4. Backend tests (xUnit + Moq)
Visual Studio: *Test → Run All Tests*, or `dotnet test`.
Covers valid input, null/invalid values, SqlException handling, 404s, and Teacher-only attributes.

## 5. Frontend tests (Jasmine + Karma)
Needs Node.js and Chrome.
```
cd Frontend.Tests
npm install
npm test
```
Covers success responses, error responses ($httpBackend), and Student-vs-Teacher UI visibility.

## 6. Git + GitHub
```
git init
git add .
git commit -m "Phase 6: ADO.NET full-stack app with unit tests"
git branch -M main
git remote add origin https://github.com/<you>/SchoolApp.git
git push -u origin main
```
Use `git pull` before working and `git push` after, to demonstrate check-in/check-out.

## REST API
| Method | URL | Access |
|---|---|---|
| POST | /api/auth/register | public |
| POST | /api/auth/login | public (returns JWT) |
| GET | /api/courses, /api/courses/{id} | Student + Teacher |
| POST / PUT / DELETE | /api/courses[/{id}] | Teacher only |
