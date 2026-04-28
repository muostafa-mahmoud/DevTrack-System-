using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class Milestone
    {
        public int Id { get; set; }
        public int RoadmapId { get; set; }
        public string Title { get; set; }
        public int Order { get; set; }

        public virtual Roadmap Roadmap { get; set; }
        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
