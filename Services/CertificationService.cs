using System;
using System.Linq;
using System.Threading.Tasks;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace DevTrackSystem.Services
{
    public interface ICertificationService
    {
        Task<Certification> IssueCertificateAsync(string userId, int trackId);
        Task<bool> IsEligibleForCertificateAsync(string userId, int trackId);
    }

    public class CertificationService : ICertificationService
    {
        private readonly ApplicationDbContext _context;

        public CertificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsEligibleForCertificateAsync(string userId, int trackId)
        {
            var userTrack = await _context.UserTracks
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TrackId == trackId);

            if (userTrack == null) return false;

            // Check if all tasks in the track are completed with passing status
            var trackTasks = await _context.EngineeringTasks
                .Where(t => t.Phase.TrackId == trackId)
                .Select(t => t.Id)
                .ToListAsync();

            if (!trackTasks.Any()) return false;

            var completedTasks = await _context.TaskSubmissions
                .Where(s => s.UserId == userId && trackTasks.Contains(s.TaskId) && s.Status == SubmissionStatus.Pass)
                .Select(s => s.TaskId)
                .Distinct()
                .CountAsync();

            return completedTasks == trackTasks.Count;
        }

        public async Task<Certification> IssueCertificateAsync(string userId, int trackId)
        {
            if (!await IsEligibleForCertificateAsync(userId, trackId))
                throw new Exception("User has not completed all required tasks for this track.");

            var existing = await _context.Certifications
                .FirstOrDefaultAsync(c => c.UserId == userId && c.TrackId == trackId);

            if (existing != null) return existing;

            var track = await _context.Tracks.FindAsync(trackId);
            
            var cert = new Certification
            {
                UserId = userId,
                TrackId = trackId,
                CertificateId = $"DT-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                IssuedAt = DateTime.UtcNow,
                IsVerified = true,
                MetadataJson = "{\"score\": 95, \"verified_by\": \"DevTrack AI Engine\"}"
            };

            _context.Certifications.Add(cert);
            await _context.SaveChangesAsync();

            return cert;
        }
    }
}
