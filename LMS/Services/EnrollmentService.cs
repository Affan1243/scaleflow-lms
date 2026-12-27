using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;

namespace LMS.Services
{
    public class EnrollmentService
    {
        private readonly AppDbContext _context;

        public EnrollmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> EnrollUserAsync(int userId, int courseId)
        {
            // Check if already enrolled
            if (await _context.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == courseId))
                return true;

            // 1. Create Enrollment
            var enrollment = new Enrollment { UserId = userId, CourseId = courseId, Status = EnrollmentStatus.Active };
            _context.Enrollments.Add(enrollment);

            var course = await _context.Courses
                .Include(c => c.Sections).ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course != null)
            {
                foreach (var section in course.Sections)
                {
                    foreach (var lesson in section.Lessons)
                    {
                        _context.Progresses.Add(new Progress
                        {
                            UserId = userId,
                            LessonId = lesson.Id,
                            WatchedSecs = 0,
                            Completed = false
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Course>> GetUserEnrollmentsAsync(int userId)
        {
            return await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course).ThenInclude(c => c.Sections).ThenInclude(s => s.Lessons)
                .Select(e => e.Course)
                .ToListAsync();
        }
    }
}