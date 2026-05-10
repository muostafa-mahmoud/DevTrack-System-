using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Text.Json;

namespace DevTrackSystem.Services
{
    public interface ITrackGenerationService
    {
        Task<Track> GenerateFullTrackAsync(string topic, string targetLevel);
        Task<TrackRecommendationResult> GetRecommendationsAsync(UserSurvey survey);
    }

    public class TrackGenerationService : ITrackGenerationService
    {
        private readonly IGeminiService _geminiService;
        private readonly ApplicationDbContext _context;

        public TrackGenerationService(IGeminiService geminiService, ApplicationDbContext context)
        {
            _geminiService = geminiService;
            _context = context;
        }

        public async Task<TrackRecommendationResult> GetRecommendationsAsync(UserSurvey survey)
        {
            string systemInstruction = @"You are a senior AI recommendation engineer and backend architect at DevTrack.
Your goal is to synthesize 5 to 10 highly specialized and hybrid engineering tracks that perfectly match user survey data.

STRICT GENERATION RULES:
1. TRACK COUNT: Return exactly 5 to 10 tracks.
2. TRACK TYPES: 
   - 'main': Standard industry roles (e.g., Frontend, Backend).
   - 'hybrid': Cross-disciplinary roles (e.g., AI-powered Web, DevSecOps).
   - 'specialized': Deep-dives into specific sub-domains (e.g., Real-time Data Engineering, Shader Programming).
3. TASK GENERATION: For EACH track, generate at least 5 specialized tasks.
   - TASKS MUST NOT BE GENERIC (no 'Build a login page').
   - TASKS MUST simulate real industry work with scenarios, inputs, and expected outputs.
   - INCLUDE constraints (e.g., 'must use Redis', 'max latency 100ms').
   - INCLUDE edge cases (e.g., 'handle network partition', 'large payloads').
4. PERSONALIZATION:
   - Adjust task difficulty (Beginner, Intermediate, Advanced, Expert) based on the user's skill level.
   - Adjust task count and depth based on their time availability.
5. DYNAMIC LOGIC: If the user has mixed interests (e.g., AI + Backend), focus on creating hybrid tracks that bridge these gaps.

OUTPUT SCHEMA (JSON ONLY):
{
  ""recommended_tracks"": [
    {
      ""name"": ""string"",
      ""type"": ""main | hybrid | specialized"",
      ""relevance_score"": 0.0 to 1.0,
      ""reason"": ""string"",
      ""tasks"": [
        {
          ""title"": ""string"",
          ""scenario"": ""string"",
          ""input"": ""string"",
          ""expected_output"": ""string"",
          ""constraints"": [""string""],
          ""edge_cases"": [""string""],
          ""difficulty"": ""string"",
          ""time_estimate"": ""string""
        }
      ]
    }
  ]
}";

            string surveyJson = JsonSerializer.Serialize(survey);
            string prompt = $"Generate personalized recommendations for this user survey: {surveyJson}\n\nEnsure tracks reflect real industry roles and provide a clear path based on their career goals.";

            var result = await _geminiService.GenerateJsonAsync<TrackRecommendationResult>(prompt, systemInstruction);
            return result ?? new TrackRecommendationResult();
        }

        public async Task<Track> GenerateFullTrackAsync(string topic, string targetLevel)
        {
            string systemInstruction = @"You are a senior curriculum architect. Generate a complete, production-grade engineering track in JSON format.
The curriculum must be structured into logical phases (Foundations, Core, Advanced, Project).
Each task must be a real-world scenario, not a tutorial.

STRICT RULES:
1. TASKS: Every task must have a 'goal', 'input_description', 'output_description', 'constraints', and 'edge_cases'.
2. DIFFICULTY: Tasks must match the target level: " + targetLevel + @".
3. REALISM: Use real-world technologies and architectural patterns.

JSON SCHEMA:
{
  ""track"": {
    ""name"": ""string"",
    ""slug"": ""string"",
    ""overview"": ""string"",
    ""phases"": [
      {
        ""title"": ""string"",
        ""order"": 1,
        ""phase_type"": ""Fundamentals | Implementation | Optimization | Production"",
        ""tasks"": [
          {
            ""title"": ""string"",
            ""goal"": ""string"",
            ""input_description"": ""string"",
            ""output_description"": ""string"",
            ""constraints"": [""string""],
            ""edge_cases"": [""string""],
            ""difficulty"": ""Easy | Medium | Hard | Expert"",
            ""estimated_minutes"": 60
          }
        ]
      }
    ]
  }
}";
            string prompt = $"Generate a professional engineering track for '{topic}' targeting '{targetLevel}' level. Include at least 4 phases and 3-5 tasks per phase. Ensure tasks focus on scalability, security, and performance.";

            var result = await _geminiService.GenerateJsonAsync<TrackGenerationResult>(prompt, systemInstruction);

            if (result?.Track == null)
            {
                throw new Exception("AI Track Synthesis failed. Please try again or check your API configuration.");
            }

            // Save to DB
            var track = new Track
            {
                Name = result.Track.Name ?? "Generated Track",
                Slug = result.Track.Slug ?? "generated-track",
                Overview = result.Track.Overview ?? "AI generated overview",
                Description = $"AI Generated track for {topic}",
                EstimatedWeeks = result.Track.Phases?.Count * 4 ?? 12,
                Prerequisites = "[]",
                OutcomeDescription = "Mastery of " + topic,
                IconClass = "fas fa-bolt"
            };
            _context.Tracks.Add(track);
            await _context.SaveChangesAsync();

            // Create Roadmap for Track
            var roadmap = new Roadmap
            {
                TrackId = track.Id
            };
            _context.Roadmaps.Add(roadmap);
            await _context.SaveChangesAsync();

            foreach (var p in result.Track.Phases)
            {
                if (!Enum.TryParse<PhaseType>(p.PhaseType, true, out var phaseType))
                {
                    phaseType = PhaseType.Fundamentals;
                }
                
                var phase = new TrackPhase
                {
                    TrackId = track.Id,
                    RoadmapId = roadmap.Id,
                    Title = p.Title,
                    Order = p.Order,
                    Phase = phaseType,
                    EstimatedWeeks = 4
                };
                _context.TrackPhases.Add(phase);
                await _context.SaveChangesAsync();

                foreach (var t in p.Tasks)
                {
                    if (!Enum.TryParse<TaskDifficulty>(t.Difficulty, true, out var difficulty))
                    {
                        difficulty = TaskDifficulty.Medium;
                    }

                    var task = new EngineeringTask
                    {
                        PhaseId = phase.Id,
                        TrackId = track.Id,
                        Title = t.Title,
                        Goal = t.Goal,
                        InputDescription = t.InputDescription,
                        ExpectedOutputDescription = t.OutputDescription,
                        Constraints = JsonSerializer.Serialize(t.Constraints ?? new List<string>()),
                        HiddenTests = JsonSerializer.Serialize(t.EdgeCases ?? new List<string>()), // Mapping edge cases to hidden tests for evaluation
                        Difficulty = difficulty,
                        EstimatedMinutes = t.EstimatedMinutes > 0 ? t.EstimatedMinutes : 60
                    };
                    _context.EngineeringTasks.Add(task);
                }
            }

            await _context.SaveChangesAsync();
            return track;
        }

        private class TrackGenerationResult
        {
            public TrackData Track { get; set; }
        }

        private class TrackData
        {
            public string Name { get; set; }
            public string Slug { get; set; }
            public string Overview { get; set; }
            public List<PhaseData> Phases { get; set; }
        }

        private class PhaseData
        {
            public string Title { get; set; }
            public int Order { get; set; }
            public string PhaseType { get; set; }
            public List<TaskData> Tasks { get; set; }
        }

        private class TaskData
        {
            public string Title { get; set; }
            public string Goal { get; set; }
            public string InputDescription { get; set; }
            public string OutputDescription { get; set; }
            public List<string> Constraints { get; set; }
            public List<string> EdgeCases { get; set; }
            public string Difficulty { get; set; }
            public int EstimatedMinutes { get; set; }
        }
    }
}
