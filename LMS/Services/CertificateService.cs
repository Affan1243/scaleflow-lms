using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;

namespace LMS.Services
{
    public class CertificateService
    {
        private readonly AppDbContext _context;

        public CertificateService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Certificate>> GetUserCertificatesAsync(int userId)
        {
            return await _context.Certificates
                .Include(c => c.Course)
                .ThenInclude(course => course.Instructor)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.IssuedAt)
                .ToListAsync();
        }

        public async Task<Certificate> GetCertificateByUniqueIdAsync(string uniqueId)
        {
            return await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .ThenInclude(course => course.Instructor)
                .FirstOrDefaultAsync(c => c.CertUniqueId == uniqueId);
        }
    }
}