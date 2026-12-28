# ScaleFlow LMS

ScaleFlow LMS is a learning management system built with Blazor and MySQL. It brings video courses, lesson progress, completion certificates, and instructor-led course publishing into one web app.

[Features](#features) · [Screenshots](#screenshots) · [Run locally](#run-locally) · [Project structure](#project-structure)

![ScaleFlow LMS homepage with the course catalog entry point and featured courses](docs/screenshots/home.png)

## Features

| Role | What you can do |
| --- | --- |
| Student | Search and filter the catalog, enroll in courses, resume video lessons, and share or print certificates after completing a course. |
| Instructor | Organize courses into sections and lessons, upload thumbnails and videos, and submit courses for review. Revise and resubmit courses using admin feedback. |
| Administrator | Approve, reject, or unpublish courses, manage accounts, and view recent enrollments and six-month enrollment trends. |

The optional Groq-powered tutor answers questions from inside the course player. It sends the course title, instructor name, and current chat history to Groq.

## Screenshots

### Student certificates

![My Certificates page with two completed courses and controls to view or copy each certificate link](docs/screenshots/student-certificates.png)

### Instructor course creation

<img src="docs/screenshots/instructor-course-creation.png" alt="Instructor course creation form with fields for the title, URL slug, description, category, and thumbnail" width="530">

### Admin dashboard

![Admin dashboard with user and course totals, a six-month enrollment chart, and recent enrollments](docs/screenshots/admin-dashboard.png)

## Run locally

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MySQL Server 8.x](https://dev.mysql.com/downloads/mysql/)
- [Visual Studio Code](https://code.visualstudio.com/) and [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) for editing in VS Code

### 1. Open the solution folder

```bash
git clone https://github.com/Affan1243/scaleflow-lms.git
cd scaleflow-lms
```

In VS Code, choose **File → Open Folder** and select the folder that contains `LMS.sln`. This is the root of the clone.

### 2. Configure MySQL

Start MySQL and create a database. Use a local MySQL account with permission to apply migrations and read and write data in that database.

```sql
CREATE DATABASE IF NOT EXISTS lms_db CHARACTER SET utf8mb4;
```

Create `LMS/appsettings.Development.json` next to `LMS/LMS.csproj` and enter your local MySQL credentials. Set `AI_API_KEY` to a Groq key to use the tutor. Git ignores this file.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=lms_db;User=YOUR_MYSQL_USER;Password=YOUR_MYSQL_PASSWORD"
  },
  "AI_API_KEY": ""
}
```

### 3. Start the app

Run these commands from the folder containing `LMS.sln`.

```bash
dotnet restore LMS.sln
dotnet run --project ./LMS/LMS.csproj --launch-profile http
```

Open [http://localhost:5164](http://localhost:5164). The app applies EF Core migrations at startup and seeds a fresh database with three published courses and a demo administrator.

### Try the demo

1. Register as a **Student** and enroll in a sample course from **Browse Courses**. Mark each lesson complete to earn a certificate.
2. Register as an **Instructor**. Create a course, add a section and lesson, and submit it for review.
3. Sign in as the demo **Administrator** with `admin@gmail.com` and the password `admin`. Open **Admin Hub** to review and approve the course.

> **Local demo only.** The app stores passwords in plain text and seeds a fixed admin password. Use disposable accounts and run it locally.

## Tech stack

- **Web app** — C#, ASP.NET Core 8, and Blazor with interactive server rendering.
- **Data** — MySQL, EF Core 9, and the Pomelo MySQL provider.
- **Browser features** — Chart.js for admin analytics and JavaScript interop for video playback and uploads.
- **AI tutor** — Groq API integration from the course player.

## Project structure

```text
LMS.sln              Visual Studio solution
docs/screenshots/    Demo screenshots for the README
LMS/
├── Components/      Razor pages, layouts, and the tutor component
├── Data/            EF Core database context
├── Migrations/      MySQL schema migrations
├── Models/          Users, courses, lessons, and learning records
├── Services/        Course workflows, progress, certificates, uploads, and AI
├── wwwroot/         CSS and JavaScript
└── Program.cs       App startup, migrations, and demo data
```

Course media and avatars uploaded during local testing are stored in `LMS/wwwroot/uploads/`.
