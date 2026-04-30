using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class Track
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }                   // e.g. "frontend"
        public string Description { get; set; }
        public string Overview { get; set; }               // Rich overview text
        public string Prerequisites { get; set; }          // JSON array of strings
        public string OutcomeDescription { get; set; }     // What the engineer can do after
        public int EstimatedWeeks { get; set; }
        public string IconClass { get; set; }              // e.g. "fas fa-code"
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<UserTrack> UserTracks { get; set; } = new List<UserTrack>();
        public virtual Roadmap Roadmap { get; set; }
        public virtual ICollection<TrackPhase> Phases { get; set; } = new List<TrackPhase>();
        public virtual ICollection<SkillNode> SkillNodes { get; set; } = new List<SkillNode>();
        public virtual ICollection<DevProject> Projects { get; set; } = new List<DevProject>();
    }
}