using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;

namespace LMS.Services
{
    public class CourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetInstructorCoursesAsync(int instructorId)
        {
            return await _context.Courses
                .Include(c => c.Sections)
                .ThenInclude(s => s.Lessons)
                .Where(c => c.InstructorId == instructorId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Course> GetCourseByIdAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.Sections)
                .ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(c => c.Id == courseId);
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task AddSectionAsync(Section section)
        {
            _context.Sections.Add(section);
            await _context.SaveChangesAsync();
        }

        public async Task AddLessonAsync(Lesson lesson)
        {
            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCourseStatusAsync(int courseId, CourseStatus status)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course != null)
            {
                course.Status = status;
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<Course>> GetPublishedCoursesAsync(string searchTerm = "", string category = "", int page = 1, int pageSize = 12)
        {
            var query = _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Sections)
                .ThenInclude(s => s.Lessons)
                .Where(c => c.Status == CourseStatus.Published)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchTerm) || c.Description.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(c => c.Category == category);
            }

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetPublishedCoursesCountAsync(string searchTerm = "", string category = "")
        {
            var query = _context.Courses.Where(c => c.Status == CourseStatus.Published).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(c => c.Title.Contains(searchTerm));
            if (!string.IsNullOrWhiteSpace(category)) query = query.Where(c => c.Category == category);

            return await query.CountAsync();
        }

        public async Task<Course> GetCourseBySlugAsync(string slug)
        {
            return await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Sections)
                .ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(c => c.Slug == slug && c.Status == CourseStatus.Published);
        }

        public static string GenerateSlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return "course";
            string str = title.ToLowerInvariant();
            // Remove invalid chars
            str = System.Text.RegularExpressions.Regex.Replace(str, @"[^a-z0-9\s-]", "");
            // Convert multiple spaces into a single space
            str = System.Text.RegularExpressions.Regex.Replace(str, @"\s+", " ").Trim();
            // Cut and trim to 50 chars max
            str = str.Substring(0, str.Length <= 50 ? str.Length : 50).Trim();
            // Replace spaces with hyphens
            str = System.Text.RegularExpressions.Regex.Replace(str, @"\s", "-");
            return string.IsNullOrEmpty(str) ? "course" : str;
        }

        public async Task<string> GenerateUniqueSlugAsync(string title, int? excludeCourseId = null)
        {
            string baseSlug = GenerateSlug(title);
            string slug = baseSlug;
            int suffix = 1;

            while (await _context.Courses.AnyAsync(c => c.Slug == slug && (excludeCourseId == null || c.Id != excludeCourseId)))
            {
                slug = $"{baseSlug}-{suffix}";
                suffix++;
            }

            return slug;
        }

        public async Task UpdateCourseAsync(Course course)
        {
            // Every edit goes back to pending review so admin can approve the changes
            course.Status = CourseStatus.PendingReview;
            course.ReviewNote = string.Empty;
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCourseAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }

        // Admin approves a pending/draft course → Published
        public async Task ApproveCourseAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return;
            course.Status     = CourseStatus.Published;
            course.ReviewNote = string.Empty;
            await _context.SaveChangesAsync();
        }

        // Admin rejects a pending course → Draft, stores reason for the instructor
        public async Task RejectCourseAsync(int courseId, string reason)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return;
            course.Status     = CourseStatus.Draft;
            course.ReviewNote = reason ?? string.Empty;
            await _context.SaveChangesAsync();
        }

        // Get all courses pending review (for admin)
        public async Task<List<Course>> GetPendingReviewCoursesAsync()
        {
            return await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Sections).ThenInclude(s => s.Lessons)
                .Include(c => c.Enrollments)
                .Where(c => c.Status == CourseStatus.PendingReview)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
    }
}