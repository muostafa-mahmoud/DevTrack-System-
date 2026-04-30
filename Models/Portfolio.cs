using System;

namespace DevTrackSystem.Models
{
    /// <summary>
    /// Auto-generated portfolio for a user, optionally published to GitHub.
    /// </summary>
    public class Portfolio
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string GithubUsername { get; set; }
        public string GithubAccessToken { get; set; }    // Encrypted OAuth token (if connected)
        public string GeneratedReadme { get; set; }       // Markdown content
        public string PublishedRepoUrl { get; set; }      // If pushed to GitHub
        public bool IsPublished { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ApplicationUser User { get; set; }
    }
}
