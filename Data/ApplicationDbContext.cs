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

        // ── CORE TRACK ENGINE ────────────────────────────────────────────────────
        public DbSet<Track> Tracks { get; set; }
        public DbSet<UserTrack> UserTracks { get; set; }
        public DbSet<Roadmap> Roadmaps { get; set; }
        public DbSet<TrackPhase> TrackPhases { get; set; }
        public DbSet<SkillNode> SkillNodes { get; set; }

        // ── TASK ENGINE ──────────────────────────────────────────────────────────
        public DbSet<EngineeringTask> EngineeringTasks { get; set; }
        public DbSet<TaskSubmission> TaskSubmissions { get; set; }

        // Legacy alias so existing code using _context.Tasks still compiles
        public DbSet<TaskItem> Tasks { get; set; }

        // ── PROJECT SYSTEM ────────────────────────────────────────────────────────
        public DbSet<DevProject> DevProjects { get; set; }
        public DbSet<ProjectSubmission> ProjectSubmissions { get; set; }

        // Legacy alias
        public DbSet<Project> Projects { get; set; }

        // ── SKILL SCORING ─────────────────────────────────────────────────────────
        public DbSet<UserSkillScore> UserSkillScores { get; set; }

        // ── SURVEY / ASSESSMENT ───────────────────────────────────────────────────
        public DbSet<SurveyAnswer> SurveyAnswers { get; set; }

        // ── SOFT SKILLS ───────────────────────────────────────────────────────────
        public DbSet<SoftSkill> SoftSkills { get; set; }
        public DbSet<UserSoftSkill> UserSoftSkills { get; set; }

        // ── AI CHATBOT ────────────────────────────────────────────────────────────
        public DbSet<ChatSession> ChatSessions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }

        // ── HIRING PIPELINE ───────────────────────────────────────────────────────
        public DbSet<Company> Companies { get; set; }
        public DbSet<JobPosting> JobPostings { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }

        // ── MARKET ALIGNMENT ─────────────────────────────────────────────────────
        public DbSet<MarketSkillSignal> MarketSkillSignals { get; set; }

        // ── ANTI-CHEAT ────────────────────────────────────────────────────────────
        public DbSet<CheatFlag> CheatFlags { get; set; }

        // ── PORTFOLIO ─────────────────────────────────────────────────────────────
        public DbSet<Portfolio> Portfolios { get; set; }
        
        // ── CERTIFICATIONS ────────────────────────────────────────────────────────
        public DbSet<Certification> Certifications { get; set; }

        // ── ANALYTICS ─────────────────────────────────────────────────────────────
        public DbSet<UserActivityLog> UserActivityLogs { get; set; }

        // ── MILESTONES (legacy) ───────────────────────────────────────────────────
        public DbSet<Milestone> Milestones { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ── UserTrack ──────────────────────────────────────────────────────────
            builder.Entity<UserTrack>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTracks)
                .HasForeignKey(ut => ut.UserId);

            builder.Entity<UserTrack>()
                .HasOne(ut => ut.Track)
                .WithMany(t => t.UserTracks)
                .HasForeignKey(ut => ut.TrackId);

            // ── SurveyAnswer ───────────────────────────────────────────────────────
            builder.Entity<SurveyAnswer>()
                .HasOne(sa => sa.User)
                .WithMany(u => u.SurveyAnswers)
                .HasForeignKey(sa => sa.UserId);

            // ── Roadmap ↔ Track (1-to-1) ───────────────────────────────────────────
            builder.Entity<Roadmap>()
                .HasOne(r => r.Track)
                .WithOne(t => t.Roadmap)
                .HasForeignKey<Roadmap>(r => r.TrackId);

            // ── TrackPhase → Track ─────────────────────────────────────────────────
            builder.Entity<TrackPhase>()
                .HasOne(tp => tp.Track)
                .WithMany(t => t.Phases)
                .HasForeignKey(tp => tp.TrackId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TrackPhase>()
                .HasOne(tp => tp.Roadmap)
                .WithMany(r => r.Milestones)
                .HasForeignKey(tp => tp.RoadmapId)
                .OnDelete(DeleteBehavior.NoAction);

            // Milestone inherits TrackPhase (TPH by default)
            builder.Entity<Milestone>().HasBaseType<TrackPhase>();

            // ── SkillNode → Track & TrackPhase ─────────────────────────────────────
            builder.Entity<SkillNode>()
                .HasOne(sn => sn.Track)
                .WithMany(t => t.SkillNodes)
                .HasForeignKey(sn => sn.TrackId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SkillNode>()
                .HasOne(sn => sn.Phase)
                .WithMany(tp => tp.SkillNodes)
                .HasForeignKey(sn => sn.PhaseId)
                .OnDelete(DeleteBehavior.NoAction);

            // ── EngineeringTask → TrackPhase & SkillNode ───────────────────────────
            builder.Entity<EngineeringTask>()
                .HasOne(et => et.Phase)
                .WithMany(tp => tp.Tasks)
                .HasForeignKey(et => et.PhaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<EngineeringTask>()
                .HasOne(et => et.SkillNode)
                .WithMany(sn => sn.Tasks)
                .HasForeignKey(et => et.SkillNodeId)
                .OnDelete(DeleteBehavior.NoAction);

            // ── TaskSubmission → User & EngineeringTask ────────────────────────────
            builder.Entity<TaskSubmission>()
                .HasOne(ts => ts.User)
                .WithMany()
                .HasForeignKey(ts => ts.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TaskSubmission>()
                .HasOne(ts => ts.Task)
                .WithMany(t => t.Submissions)
                .HasForeignKey(ts => ts.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── TaskItem (legacy) → Milestone ──────────────────────────────────────
            builder.Entity<TaskItem>()
                .HasOne(t => t.Milestone)
                .WithMany()
                .HasForeignKey(t => t.MilestoneId)
                .OnDelete(DeleteBehavior.NoAction);

            // ── DevProject → Track & Roadmap ───────────────────────────────────────
            builder.Entity<DevProject>()
                .HasOne(dp => dp.Track)
                .WithMany(t => t.Projects)
                .HasForeignKey(dp => dp.TrackId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DevProject>()
                .HasOne(dp => dp.Roadmap)
                .WithMany(r => r.Projects)
                .HasForeignKey(dp => dp.RoadmapId)
                .OnDelete(DeleteBehavior.NoAction);

            // Project (alias) inherits DevProject (TPH)
            builder.Entity<Project>().HasBaseType<DevProject>();

            // ── ProjectSubmission → User & DevProject ──────────────────────────────
            builder.Entity<ProjectSubmission>()
                .HasOne(ps => ps.User)
                .WithMany()
                .HasForeignKey(ps => ps.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProjectSubmission>()
                .HasOne(ps => ps.Project)
                .WithMany(dp => dp.Submissions)
                .HasForeignKey(ps => ps.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── UserSkillScore → User & SkillNode ──────────────────────────────────
            builder.Entity<UserSkillScore>()
                .HasOne(uss => uss.User)
                .WithMany()
                .HasForeignKey(uss => uss.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserSkillScore>()
                .HasOne(uss => uss.SkillNode)
                .WithMany(sn => sn.UserScores)
                .HasForeignKey(uss => uss.SkillNodeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint: one score record per user per skill
            builder.Entity<UserSkillScore>()
                .HasIndex(uss => new { uss.UserId, uss.SkillNodeId })
                .IsUnique();

            // ── SoftSkill ↔ UserSoftSkill ──────────────────────────────────────────
            builder.Entity<UserSoftSkill>()
                .HasOne(uss => uss.User)
                .WithMany(u => u.UserSoftSkills)
                .HasForeignKey(uss => uss.UserId);

            builder.Entity<UserSoftSkill>()
                .HasOne(uss => uss.SoftSkill)
                .WithMany(ss => ss.UserSoftSkills)
                .HasForeignKey(uss => uss.SoftSkillId);

            // ── ChatSession → User ──────────────────────────────────────────────────
            builder.Entity<ChatSession>()
                .HasOne(cs => cs.User)
                .WithMany()
                .HasForeignKey(cs => cs.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ChatMessage>()
                .HasOne(cm => cm.Session)
                .WithMany(cs => cs.Messages)
                .HasForeignKey(cm => cm.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Hiring ─────────────────────────────────────────────────────────────
            builder.Entity<JobPosting>()
                .HasOne(jp => jp.Company)
                .WithMany(c => c.JobPostings)
                .HasForeignKey(jp => jp.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobApplication>()
                .HasOne(ja => ja.User)
                .WithMany()
                .HasForeignKey(ja => ja.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<JobApplication>()
                .HasOne(ja => ja.Job)
                .WithMany(jp => jp.Applications)
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── CheatFlag → TaskSubmission (1-to-1) ────────────────────────────────
            builder.Entity<CheatFlag>()
                .HasOne(cf => cf.Submission)
                .WithOne(ts => ts.CheatFlag)
                .HasForeignKey<CheatFlag>(cf => cf.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Portfolio → User (1-to-1) ──────────────────────────────────────────
            builder.Entity<Portfolio>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Portfolio>()
                .HasIndex(p => p.UserId)
                .IsUnique();

            // ── UserActivityLog → User ──────────────────────────────────────────────
            builder.Entity<UserActivityLog>()
                .HasOne(ual => ual.User)
                .WithMany()
                .HasForeignKey(ual => ual.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Certification ──────────────────────────────────────────────────────
            builder.Entity<Certification>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Certification>()
                .HasOne(c => c.Track)
                .WithMany()
                .HasForeignKey(c => c.TrackId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Roadmap ────────────────────────────────────────────────────────────
            // ── Market Alignment Indexing ──────────────────────────────────────────────
            builder.Entity<MarketSkillSignal>()
                .HasIndex(m => m.SkillName);

            // ── Track Indexing ───────────────────────────────────────────────────────
            builder.Entity<Track>()
                .HasIndex(t => t.Slug)
                .IsUnique();
        }
    }
}