# ScaleFlow LMS

ScaleFlow LMS is a learning management system built with Blazor and MySQL. Students can enroll in video courses, track their progress, and earn completion certificates. Instructors create and submit courses, and administrators review submissions and manage the catalog.

## What you can do

| Role | Features |
| --- | --- |
| Student | Search and filter the course catalog, enroll in courses, resume lessons, and view, share, or print completion certificates. |
| Instructor | Create course sections and lessons, upload thumbnails and videos, submit courses for review, and revise courses using admin feedback. |
| Administrator | Approve, reject, or unpublish courses, manage user accounts, and view enrollment trends. |

The course player also has an optional AI tutor powered by Groq. Its prompts include the course title, instructor name, and current chat history.

## Run locally in VS Code

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), [MySQL Server 8.x](https://dev.mysql.com/downloads/mysql/), and [Visual Studio Code](https://code.visualstudio.com/). Install [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) for C# support in VS Code.
2. In VS Code, choose **File → Open Folder** and select the folder that contains `LMS.sln`. For a GitHub clone, this is the root of the clone.
3. Start MySQL and create an empty database named `lms_db`. Use a local MySQL account with permission to create and update tables in that database.

   ```sql
   CREATE DATABASE IF NOT EXISTS lms_db CHARACTER SET utf8mb4;
   ```

4. Create `LMS/appsettings.Development.json` next to `LMS/LMS.csproj`. Replace the example username and password with your local MySQL credentials. Add a Groq API key if you want to use the tutor. Git ignores this file.

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Port=3306;Database=lms_db;User=YOUR_MYSQL_USER;Password=YOUR_MYSQL_PASSWORD"
     },
     "AI_API_KEY": ""
   }
   ```

5. Open a terminal in VS Code and run the following from the folder containing `LMS.sln`.

   ```powershell
   dotnet restore LMS.sln
   dotnet run --project ./LMS/LMS.csproj --launch-profile http
   ```

6. Open [http://localhost:5164](http://localhost:5164). On startup, the app applies EF Core migrations and seeds a fresh database with three published courses and a demo administrator.

## Try the course workflow

1. Register as a **Student**, open **Browse Courses**, and enroll in a sample course. Complete its lessons to earn a certificate.
2. Register as an **Instructor**, create a course, add a section and lesson, and submit the course for review.
3. Sign in as the local demo **Administrator** with `admin@gmail.com` and the password `admin`. Open **Admin Hub** and go to **Courses** to review the submission.

Use disposable accounts for this coursework demo. The app currently stores passwords in plain text and seeds a fixed administrator password, so keep the running app local.

## Project structure

```text
LMS.sln            Visual Studio solution
LMS/
├── Components/    Razor pages, layouts, and the tutor component
├── Data/          Entity Framework database context
├── Migrations/    MySQL schema migrations
├── Models/        Users, courses, sections, lessons, and learning records
├── Services/      Course workflows, progress, certificates, uploads, and AI
├── wwwroot/       CSS and JavaScript for the course player, uploads, and charts
└── Program.cs     Startup, database migration, and demo seeding
```

The app uses ASP.NET Core 8 with interactive server-rendered Blazor components, EF Core 9 with the Pomelo MySQL provider, and Chart.js for admin analytics. Uploaded thumbnails, avatars, and videos are stored locally in `LMS/wwwroot/uploads/`.
