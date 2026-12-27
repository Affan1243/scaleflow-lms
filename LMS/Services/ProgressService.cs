using LMS.Data;
using LMS.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Services
{
    public class ProgressService
    {
        private readonly AppDbContext _context;

        public ProgressService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Progress>> GetUserCourseProgressAsync(int userId, int courseId)
        {
            return await _context.Progresses
                .Include(p => p.Lesson)
                .Where(p => p.UserId == userId && p.Lesson.Section.CourseId == courseId)
                .ToListAsync();
        }

        public async Task UpdateWatchTimeAsync(int userId, int lessonId, int seconds)
        {
            var progress = await _context.Progresses.FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == lessonId);
            if (progress != null && !progress.Completed)
            {
                progress.WatchedSecs = seconds;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> MarkLessonCompleteAsync(int userId, int lessonId)
        {
            var progress = await _context.Progresses.Include(p => p.Lesson).ThenInclude(l => l.Section).FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == lessonId);
            if (progress == null || progress.Completed) return false;

            progress.Completed = true;
            progress.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var courseId = progress.Lesson.Section.CourseId;
            var allProgress = await GetUserCourseProgressAsync(userId, courseId);

            if (allProgress.All(p => p.Completed))
            {
                // Issue Certificate if one doesn't exist
                if (!await _context.Certificates.AnyAsync(c => c.UserId == userId && c.CourseId == courseId))
                {
                    _context.Certificates.Add(new Certificate { UserId = userId, CourseId = courseId });

                    var enrollment = await _context.Enrollments.FirstAsync(e => e.UserId == userId && e.CourseId == courseId);
                    enrollment.Status = EnrollmentStatus.Completed;

                    await _context.SaveChangesAsync();
                }
            }

            return true;
        }
    }
}