using System;
using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public enum ChatMode
    {
        TaskAssistant,
        DebugPartner,
        CodeReviewer,
        Interviewer,
        Mentor
    }

    /// <summary>
    /// A chat session in a specific AI mode, linked to user's current track/task context.
    /// </summary>
    public class ChatSession
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ChatMode Mode { get; set; }
        public int? TrackId { get; set; }
        public int? TaskId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }

    /// <summary>
    /// A single message within a ChatSession (role: User or Assistant).
    /// </summary>
    public class ChatMessage
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public string Role { get; set; }                 // "user" | "assistant"
        public string Content { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public int? TokenCount { get; set; }

        // Navigation
        public virtual ChatSession Session { get; set; }
    }
}
