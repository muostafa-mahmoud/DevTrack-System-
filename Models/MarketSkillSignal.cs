using System;

namespace DevTrackSystem.Models
{
    public enum TrendDirection
    {
        Rising,
        Stable,
        Declining
    }

    /// <summary>
    /// A market signal extracted from LinkedIn/Indeed job postings.
    /// Frequency scores drive dynamic track updates.
    /// </summary>
    public class MarketSkillSignal
    {
        public int Id { get; set; }
        public string SkillName { get; set; }             // e.g. "TypeScript", "Kubernetes"
        public string Source { get; set; }                // "LinkedIn" | "Indeed" | "Manual"
        public double FrequencyScore { get; set; }        // Normalized 0–100 based on job count
        public TrendDirection TrendDirection { get; set; }
        public string TrackSlug { get; set; }             // Which track this signal relates to
        public DateTime CapturedAt { get; set; } = DateTime.UtcNow;
        public string RawDataJson { get; set; }           // Original API response snippet
    }
}
