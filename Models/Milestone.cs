using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public enum PhaseType
    {
        Fundamentals = 1,
        Intermediate = 2,
        Advanced = 3
    }

    /// <summary>
    /// Represents a learning phase within a track (Fundamentals / Intermediate / Advanced).
    /// Previously called Milestone — extended for the full DevTrack engine.
    /// </summary>
    public class TrackPhase
    {
        public int Id { get; set; }
        public int TrackId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public PhaseType Phase { get; set; }
        public int EstimatedWeeks { get; set; }

        // Keep backward-compat alias used by legacy Roadmap nav
        public int? RoadmapId { get; set; }

        public virtual Track Track { get; set; }
        public virtual Roadmap Roadmap { get; set; }
        public virtual ICollection<SkillNode> SkillNodes { get; set; } = new List<SkillNode>();
        public virtual ICollection<EngineeringTask> Tasks { get; set; } = new List<EngineeringTask>();
    }

    /// <summary>
    /// Legacy alias kept so existing Roadmap navigation still compiles.
    /// Maps to the same TrackPhase entity in the DB.
    /// </summary>
    public class Milestone : TrackPhase { }
}
