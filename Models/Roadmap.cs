using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class Roadmap
    {
        public int Id { get; set; }
        public int TrackId { get; set; }
        
        public virtual Track Track { get; set; }
        public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}