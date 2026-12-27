using LMS.Components;
using LMS.Data;
using LMS.Models;
using LMS.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register the DbContext with the Pomelo MySQL provider
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 512 * 1024 * 1024; // 512MB limit for SignalR uploads
    });

// --- AUTHENTICATION ---
builder.Services.AddScoped<AuthenticationStateProvider, AuthService>();
builder.Services.AddAuthorizationCore();

// --- CORE LMS SERVICES ---
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<FileUploadService>();
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<ProgressService>();
builder.Services.AddScoped<CertificateService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddHttpClient<AIService>();  // AIService needs HttpClient for OpenAI API calls




// --- CONFIGURE UPLOAD LIMITS ---
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 512 * 1024 * 1024; // 512MB
});
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 512 * 1024 * 1024; // 512MB
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

// --- API UPLOAD ENDPOINT ---
app.MapPost("/api/upload", async (HttpContext context, FileUploadService fileUploadService) =>
{
    var request = context.Request;
    if (!request.HasFormContentType)
    {
        return Results.BadRequest("Invalid content type");
    }

    var form = await request.ReadFormAsync();
    var file = form.Files.GetFile("file");
    var folder = form["folder"].ToString();

    if (file == null || string.IsNullOrEmpty(folder))
    {
        return Results.BadRequest("File and folder are required");
    }

    using var stream = file.OpenReadStream();
    var path = await fileUploadService.UploadFileFromStreamAsync(stream, file.FileName, folder);
    return Results.Ok(new { url = path });
}).DisableAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// --- AUTOMATIC MIGRATIONS & SEEDING ---
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Ensure database is migrated
    context.Database.Migrate();

    // Fix any courses with empty slugs
    try
    {
        var dbCourses = context.Courses.ToList();
        bool anyUpdated = false;
        foreach (var c in dbCourses)
        {
            if (string.IsNullOrWhiteSpace(c.Slug))
            {
                string baseSlug = CourseService.GenerateSlug(c.Title);
                string uniqueSlug = baseSlug;
                int suffix = 1;
                while (dbCourses.Any(other => other.Slug == uniqueSlug && other.Id != c.Id))
                {
                    uniqueSlug = $"{baseSlug}-{suffix}";
                    suffix++;
                }
                c.Slug = uniqueSlug;
                anyUpdated = true;
            }
        }
        if (anyUpdated) context.SaveChanges();
    }
    catch { /* slug cleanup is best-effort */ }

    // Seed Admin if not exists
    var adminEmail = "admin@gmail.com";
    var adminUser = context.Users.FirstOrDefault(u => u.Email == adminEmail);
    if (adminUser == null)
    {
        adminUser = new User
        {
            Name = "LMS Admin",
            Email = adminEmail,
            Password = "admin",
            Role = UserRole.Admin,
            AvatarUrl = "",
            Bio = "System Administrator"
        };
        context.Users.Add(adminUser);
        context.SaveChanges();
    }

    // Seed Default Courses if none exist
    if (!context.Courses.Any())
    {
        var webDevCourse = new Course
        {
            InstructorId = adminUser.Id,
            Title = "Introduction to Web Development",
            Slug = "intro-to-web-dev",
            Description = "Learn the fundamentals of HTML, CSS, and JavaScript to build your first modern web application.",
            Category = "Web Development",
            ThumbnailUrl = "https://images.unsplash.com/photo-1547658719-da2b51169166?auto=format&fit=crop&w=800&q=80",
            Status = CourseStatus.Published,
            Sections = new List<Section>
            {
                new Section
                {
                    Title = "Getting Started",
                    OrderIndex = 1,
                    Lessons = new List<Lesson>
                    {
                        new Lesson
                        {
                            Title = "Welcome to the Course",
                            VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
                            Content = "Welcome to frontend development! In this lesson, we'll talk about what you will learn and how you can get the most out of this course.",
                            DurationSecs = 300,
                            OrderIndex = 1
                        },
                        new Lesson
                        {
                            Title = "Setting Up Your Workspace",
                            VideoUrl = "https://www.w3schools.com/html/movie.mp4",
                            Content = "We will download and install Visual Studio Code, setup key extensions like Live Server, and write our first line of HTML.",
                            DurationSecs = 420,
                            OrderIndex = 2
                        }
                    }
                },
                new Section
                {
                    Title = "HTML5 & CSS3 Essentials",
                    OrderIndex = 2,
                    Lessons = new List<Lesson>
                    {
                        new Lesson
                        {
                            Title = "HTML Structure & Semantics",
                            VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
                            Content = "Deep dive into headers, footers, articles, lists, links, and image markup to structure your content correctly.",
                            DurationSecs = 580,
                            OrderIndex = 1
                        },
                        new Lesson
                        {
                            Title = "Styling with Vanilla CSS",
                            VideoUrl = "https://www.w3schools.com/html/movie.mp4",
                            Content = "Make your page look stunning! We explore selectors, colors, fonts, flexbox, and simple grids to style our layouts.",
                            DurationSecs = 720,
                            OrderIndex = 2
                        }
                    }
                }
            }
        };

        var csharpCourse = new Course
        {
            InstructorId = adminUser.Id,
            Title = "Mastering C# and .NET 8",
            Slug = "mastering-csharp-net",
            Description = "Build high-performance backend systems, robust APIs, and modern full-stack web applications using ASP.NET Core.",
            Category = "Programming",
            ThumbnailUrl = "https://images.unsplash.com/photo-1555066931-4365d14bab8c?auto=format&fit=crop&w=800&q=80",
            Status = CourseStatus.Published,
            Sections = new List<Section>
            {
                new Section
                {
                    Title = "Foundations of C#",
                    OrderIndex = 1,
                    Lessons = new List<Lesson>
                    {
                        new Lesson
                        {
                            Title = "Variables, Types, and Operators",
                            VideoUrl = "https://www.w3schools.com/html/movie.mp4",
                            Content = "Learn about primitive types, nullable references, local variables, standard operations, and basic flow control logic.",
                            DurationSecs = 480,
                            OrderIndex = 1
                        },
                        new Lesson
                        {
                            Title = "Object-Oriented Programming (OOP)",
                            VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
                            Content = "Master classes, inheritance, polymorphism, encapsulation, interfaces, and abstract records in modern C#.",
                            DurationSecs = 650,
                            OrderIndex = 2
                        }
                    }
                }
            }
        };

        var aiCourse = new Course
        {
            InstructorId = adminUser.Id,
            Title = "Practical Artificial Intelligence",
            Slug = "practical-ai",
            Description = "A hands-on guide to integrating Large Language Models and building automated AI workflows and agents.",
            Category = "Artificial Intelligence",
            ThumbnailUrl = "https://images.unsplash.com/photo-1677442136019-21780efad99a?auto=format&fit=crop&w=800&q=80",
            Status = CourseStatus.Published,
            Sections = new List<Section>
            {
                new Section
                {
                    Title = "LLMs and Prompting Foundations",
                    OrderIndex = 1,
                    Lessons = new List<Lesson>
                    {
                        new Lesson
                        {
                            Title = "Introduction to Generative Models",
                            VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
                            Content = "Understand how neural networks and Transformer architectures generate text, and explore modern models like Claude and Gemini.",
                            DurationSecs = 520,
                            OrderIndex = 1
                        },
                        new Lesson
                        {
                            Title = "Advanced Prompt Engineering",
                            VideoUrl = "https://www.w3schools.com/html/movie.mp4",
                            Content = "Learn strategic prompting, system guidance, zero-shot and few-shot examples, and chain-of-thought orchestration.",
                            DurationSecs = 610,
                            OrderIndex = 2
                        }
                    }
                }
            }
        };

        context.Courses.AddRange(webDevCourse, csharpCourse, aiCourse);
        context.SaveChanges();
    }
}

app.Run();