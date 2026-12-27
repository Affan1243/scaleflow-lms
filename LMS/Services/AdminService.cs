using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;

namespace LMS.Services
{
    public class AdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            return new DashboardStats
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalEnrollments = await _context.Enrollments.CountAsync(),
                PublishedCourses = await _context.Courses.CountAsync(c => c.Status == CourseStatus.Published)
            };
        }

        public async Task<List<Enrollment>> GetRecentEnrollmentsAsync(int count = 10)
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .OrderByDescending(e => e.EnrolledAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<int>> GetEnrollmentsPerMonthAsync()
        {
            // Get last 6 months of enrollments for Chart.js
            var counts = new List<int>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);

                var count = await _context.Enrollments
                    .CountAsync(e => e.EnrolledAt >= monthStart && e.EnrolledAt < monthEnd);
                counts.Add(count);
            }
            return counts;
        }

        public async Task<List<User>> GetAllUsersAsync(string search, UserRole? roleFilter)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(u => u.Name.Contains(search) || u.Email.Contains(search));

            if (roleFilter.HasValue)
                query = query.Where(u => u.Role == roleFilter.Value);

            return await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
        }

        public async Task ToggleUserBanAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null && user.Role != UserRole.Admin) // Prevent banning other admins
            {
                user.IsBanned = !user.IsBanned;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null && user.Role != UserRole.Admin)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Course>> GetAllCoursesAdminAsync()
        {
            return await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Enrollments)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task UnpublishCourseAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course != null)
            {
                course.Status = CourseStatus.Draft;
                await _context.SaveChangesAsync();
            }
        }
    }

    public class DashboardStats
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public int PublishedCourses { get; set; }
    }
}