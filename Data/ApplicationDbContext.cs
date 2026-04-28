using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DevTrackSystem.Models;

namespace DevTrackSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<SurveyAnswer> SurveyAnswers { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<UserTrack> UserTracks { get; set; }
        public DbSet<Roadmap> Roadmaps { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<SoftSkill> SoftSkills { get; set; }
        public DbSet<UserSoftSkill> UserSoftSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Track -> UserTrack <- ApplicationUser
            builder.Entity<UserTrack>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTracks)
                .HasForeignKey(ut => ut.UserId);
                
            builder.Entity<UserTrack>()
                .HasOne(ut => ut.Track)
                .WithMany(t => t.UserTracks)
                .HasForeignKey(ut => ut.TrackId);

            // User -> SurveyAnswer
            builder.Entity<SurveyAnswer>()
                .HasOne(sa => sa.User)
                .WithMany(u => u.SurveyAnswers)
                .HasForeignKey(sa => sa.UserId);

            // Track -> Roadmap (One to One)
            builder.Entity<Roadmap>()
                .HasOne(r => r.Track)
                .WithOne(t => t.Roadmap)
                .HasForeignKey<Roadmap>(r => r.TrackId);

            // Roadmap -> Milestone
            builder.Entity<Milestone>()
                .HasOne(m => m.Roadmap)
                .WithMany(r => r.Milestones)
                .HasForeignKey(m => m.RoadmapId);

            // Milestone -> TaskItem
            builder.Entity<TaskItem>()
                .HasOne(t => t.Milestone)
                .WithMany(m => m.Tasks)
                .HasForeignKey(t => t.MilestoneId);

            // Roadmap -> Project
            builder.Entity<Project>()
                .HasOne(p => p.Roadmap)
                .WithMany(r => r.Projects)
                .HasForeignKey(p => p.RoadmapId);

            // SoftSkill -> UserSoftSkill <- ApplicationUser
            builder.Entity<UserSoftSkill>()
                .HasOne(uss => uss.User)
                .WithMany(u => u.UserSoftSkills)
                .HasForeignKey(uss => uss.UserId);

            builder.Entity<UserSoftSkill>()
                .HasOne(uss => uss.SoftSkill)
                .WithMany(ss => ss.UserSoftSkills)
                .HasForeignKey(uss => uss.SoftSkillId);
        }
    }
}