using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DevTrackSystem.Models
{
    public class UserSurvey
    {
        public List<string> Interests { get; set; } = new List<string>();
        public List<string> PreferredTechnologies { get; set; } = new List<string>();
        public string SkillLevel { get; set; } = "Entry Level";
        public string TimeAvailability { get; set; } = "Part-time";
        public string CareerGoal { get; set; } = "Software Engineer";
    }

    public class TrackRecommendationResult
    {
        [JsonPropertyName("recommended_tracks")]
        public List<RecommendedTrack> RecommendedTracks { get; set; } = new List<RecommendedTrack>();
    }

    public class RecommendedTrack
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } // main | hybrid | specialized

        [JsonPropertyName("relevance_score")]
        public double RelevanceScore { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("tasks")]
        public List<TaskRecommendation> Tasks { get; set; } = new List<TaskRecommendation>();
    }

    public class TaskRecommendation
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("scenario")]
        public string Scenario { get; set; }

        [JsonPropertyName("input")]
        public string Input { get; set; }

        [JsonPropertyName("expected_output")]
        public string ExpectedOutput { get; set; }

        [JsonPropertyName("constraints")]
        public List<string> Constraints { get; set; } = new List<string>();

        [JsonPropertyName("edge_cases")]
        public List<string> EdgeCases { get; set; } = new List<string>();

        [JsonPropertyName("difficulty")]
        public string Difficulty { get; set; }

        [JsonPropertyName("time_estimate")]
        public string TimeEstimate { get; set; }
    }

    public class RoadmapAdjustment
    {
        public string Level { get; set; }
        public string Duration { get; set; }
    }
}
