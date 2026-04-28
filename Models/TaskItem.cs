using System;

namespace DevTrackSystem.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public int MilestoneId { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? Deadline { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        
        public virtual Milestone Milestone { get; set; }
    }
}