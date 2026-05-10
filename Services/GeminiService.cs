using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace DevTrackSystem.Services
{
    public interface IGeminiService
    {
        Task<string> GenerateTextAsync(string prompt, string systemInstruction = null);
        Task<T> GenerateJsonAsync<T>(string prompt, string systemInstruction = null);
    }

    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"] ?? "YOUR_GEMINI_API_KEY_HERE";
        }

        public async Task<string> GenerateTextAsync(string prompt, string systemInstruction = null)
        {
            if (string.IsNullOrEmpty(_apiKey) || _apiKey == "YOUR_API_KEY_HERE" || _apiKey == "YOUR_GEMINI_API_KEY_HERE")
            {
                // Return a dynamic mock response for local demo/testing if API key is missing
                await Task.Delay(800); // Simulate network lag
                
                string lowerPrompt = prompt.ToLower();
                if (lowerPrompt.Contains("clean code"))
                    return "Clean Code is about writing code for humans, not just machines. Focus on meaningful naming, small functions, and avoiding side effects. Have you tried refactoring your latest task with these principles?";
                
                if (lowerPrompt.Contains("solid"))
                    return "The SOLID principles are the bedrock of OOP. Single Responsibility is often the most violated. In your current track, where do you see the most potential for separating concerns?";
                
                if (lowerPrompt.Contains("sql") || lowerPrompt.Contains("database"))
                    return "Database performance often comes down to indexing and avoiding N+1 queries. Are you using Eager Loading in your current implementation? Socratic check: Why might a 'SELECT *' be harmful in a high-scale system?";

                if (lowerPrompt.Contains("react") || lowerPrompt.Contains("frontend"))
                    return "Frontend architecture is all about state management and component composition. Are you favoring composition over inheritance? How are you handling prop drilling in your complex components?";

                return "I'm currently in 'Offline Mode' (API Key not configured), but as your Mentor, I can still guide you! That's a great question about engineering. To help you better, could you explain your current approach? Socratic hint: Think about the scalability and maintainability of your solution.";
            }

            var requestBody = new
            {
                system_instruction = systemInstruction != null ? new { parts = new[] { new { text = systemInstruction } } } : null,
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var response = await _httpClient.PostAsync($"{ApiUrl}?key={_apiKey}", 
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return $"AI Service currently unavailable (HTTP {response.StatusCode}). Please check your API key configuration. Error: {error}";
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResponse);
            
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
        }

        public async Task<T> GenerateJsonAsync<T>(string prompt, string systemInstruction = null)
        {
            if (string.IsNullOrEmpty(_apiKey) || _apiKey == "YOUR_API_KEY_HERE" || _apiKey == "YOUR_GEMINI_API_KEY_HERE")
            {
                // Return a mock JSON structure based on the request type
                if (prompt.Contains("engineering track"))
                {
                    string extractedTopic = prompt.Contains("'") ? prompt.Split("'")[1] : "Engineering";
                    var mockTrack = new
                    {
                        track = new
                        {
                            name = extractedTopic + " (Offline Demo)",
                            slug = extractedTopic.ToLower().Replace(" ", "-") + "-" + Guid.NewGuid().ToString().Substring(0, 8),
                            overview = "Master " + extractedTopic + " through production-grade tasks.",
                            phases = new[]
                            {
                                new { 
                                    title = "Foundations", 
                                    order = 1, 
                                    phase_type = "Fundamentals", 
                                    tasks = new[] { 
                                        new { 
                                            title = "Initial Architecture Setup", 
                                            goal = "Design the base system for " + extractedTopic, 
                                            input_description = "Project requirements and constraints.", 
                                            output_description = "Architecture diagram and boilerplate code.", 
                                            constraints = new[] { "Use Clean Architecture" }, 
                                            edge_cases = new[] { "High availability", "Data consistency" }, 
                                            difficulty = "Medium", 
                                            estimated_minutes = 120 
                                        } 
                                    } 
                                }
                            }
                        }
                    };
                    return JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(mockTrack), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                if (prompt.Contains("recommended_tracks") || prompt.Contains("personalized recommendations"))
                {
                    var mockRecommendations = new
                    {
                        recommended_tracks = new List<object>
                        {
                            new { 
                                name = "AI-Powered Web Architect", 
                                type = "hybrid", 
                                relevance_score = 0.95, 
                                reason = "Bridges your interest in Web and AI.",
                                tasks = new[] {
                                    new { title = "Vector DB Integration", scenario = "Setup Pinecone search.", input = "Doc embeddings", expected_output = "Query results", constraints = new[] { "Low latency" }, edge_cases = new[] { "Empty results" }, difficulty = "Advanced", time_estimate = "2h" }
                                }
                            },
                            new { 
                                name = "Cloud-Native Backend Engineer", 
                                type = "main", 
                                relevance_score = 0.88, 
                                reason = "Focuses on scalable distributed systems.",
                                tasks = new[] {
                                    new { title = "K8s Sidecar Injection", scenario = "Automate logging sidecars.", input = "Deployment YAML", expected_output = "Injected pods", constraints = new[] { "Zero downtime" }, edge_cases = new[] { "Webhook failure" }, difficulty = "Hard", time_estimate = "3h" }
                                }
                            },
                            new { 
                                name = "DevSecOps Specialist", 
                                type = "hybrid", 
                                relevance_score = 0.85, 
                                reason = "Combines Cloud with Security interests.",
                                tasks = new[] {
                                    new { title = "Automated Vulnerability Scanning", scenario = "Integrate Snyk into CI/CD.", input = "Git repo", expected_output = "Scan report", constraints = new[] { "Block on High severity" }, edge_cases = new[] { "False positives" }, difficulty = "Medium", time_estimate = "90m" }
                                }
                            },
                            new { 
                                name = "Data Streaming Architect", 
                                type = "specialized", 
                                relevance_score = 0.82, 
                                reason = "Deep dive into real-time data patterns.",
                                tasks = new[] {
                                    new { title = "Kafka Cluster Optimization", scenario = "Tuning for high throughput.", input = "Kafka config", expected_output = "200k msg/sec", constraints = new[] { "Zero msg loss" }, edge_cases = new[] { "Broker failure" }, difficulty = "Expert", time_estimate = "4h" }
                                }
                            },
                            new { 
                                name = "Modern Frontend Architect", 
                                type = "main", 
                                relevance_score = 0.80, 
                                reason = "Advanced UI patterns and performance.",
                                tasks = new[] {
                                    new { title = "Micro-Frontend Orchestration", scenario = "Federated modules setup.", input = "3 separate apps", expected_output = "Single shell", constraints = new[] { "Fast initial load" }, edge_cases = new[] { "Shared dependency conflict" }, difficulty = "Hard", time_estimate = "3h" }
                                }
                            }
                        }
                    };
                    return JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(mockRecommendations), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                return default;
            }

            string fullPrompt = prompt + "\n\nIMPORTANT: Return ONLY raw JSON. No markdown formatting, no backticks.";
            string result = await GenerateTextAsync(fullPrompt, systemInstruction);
            
            // Clean markdown if AI included it
            result = result.Replace("```json", "").Replace("```", "").Trim();
            
            try 
            {
                return JsonSerializer.Deserialize<T>(result, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                // Fallback for malformed AI response
                return default;
            }
        }
    }
}
