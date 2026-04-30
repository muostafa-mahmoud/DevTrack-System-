using System;

namespace DevTrackSystem.Models
{
    /// <summary>
    /// Append-only audit log of all user actions.
    /// Powers personalization, recommendations, and analytics.
    /// </summary>
    public class UserActivityLog
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        public string Action { get; set; }              // e.g. "TaskSubmitted", "ProjectStarted", "ChatOpened"
        public string EntityType { get; set; }          // e.g. "EngineeringTask", "DevProject"
        public int? EntityId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string MetadataJson { get; set; }        // Extra context as JSON

        // Navigation
        public virtual ApplicationUser User { get; set; }
    }
}
