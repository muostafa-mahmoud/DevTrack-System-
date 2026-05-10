using System;
using System.Linq;
using System.Collections.Generic;
using DevTrackSystem.Models;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DevTrackSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            SeedMarketSignals(context);
            SeedProjects(context);

            if (!context.Tracks.Any(t => t.Slug == "backend"))
            {
                // 1. Create Backend Engineering Track
                var backendTrack = new Track
            {
                Name = "Backend Engineering",
                Slug = "backend",
                Description = "Master server-side architecture, distributed systems, and high-performance APIs.",
                Overview = "Comprehensive path from HTTP fundamentals to Microservices.",
                EstimatedWeeks = 24,
                Prerequisites = JsonSerializer.Serialize(new List<string> { "Basic Programming", "Data Structures" }),
                OutcomeDescription = "Capable of designing and building scalable, secure backend systems for production.",
                IconClass = "fas fa-server"
            };
            context.Tracks.Add(backendTrack);
            context.SaveChanges();

            // 2. Create Roadmap
            var roadmap = new Roadmap { TrackId = backendTrack.Id };
            context.Roadmaps.Add(roadmap);
            context.SaveChanges();

            // 3. Create Phases
            var phases = new List<TrackPhase>
            {
                new TrackPhase { TrackId = backendTrack.Id, RoadmapId = roadmap.Id, Title = "Fundamentals & API Design", Order = 1, Phase = PhaseType.Fundamentals, EstimatedWeeks = 6 },
                new TrackPhase { TrackId = backendTrack.Id, RoadmapId = roadmap.Id, Title = "Databases & Persistence", Order = 2, Phase = PhaseType.Intermediate, EstimatedWeeks = 8 },
                new TrackPhase { TrackId = backendTrack.Id, RoadmapId = roadmap.Id, Title = "Distributed Systems & Cloud", Order = 3, Phase = PhaseType.Advanced, EstimatedWeeks = 10 }
            };
            context.TrackPhases.AddRange(phases);
            context.SaveChanges();

            // 3. Create Skill Nodes (Roadmap)
            var nodes = new List<SkillNode>
            {
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[0].Id, Name = "HTTP/S Protocols", Category = "Fundamentals", Order = 1 },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[0].Id, Name = "RESTful API Design", Category = "Fundamentals", Order = 2, DependsOnSkillIds = "[1]" },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[1].Id, Name = "SQL & Relational Design", Category = "Intermediate", Order = 1, DependsOnSkillIds = "[2]" },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[1].Id, Name = "NoSQL Patterns", Category = "Intermediate", Order = 2, DependsOnSkillIds = "[3]" },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[0].Id, Name = "Auth & API Security", Category = "Fundamentals", Order = 3, DependsOnSkillIds = "[2]" },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[2].Id, Name = "Caching & Redis", Category = "Advanced", Order = 1, DependsOnSkillIds = "[3]" },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[2].Id, Name = "Message Queues", Category = "Advanced", Order = 2, DependsOnSkillIds = "[6]" },
                new SkillNode { TrackId = backendTrack.Id, PhaseId = phases[2].Id, Name = "Microservices Architecture", Category = "Advanced", Order = 3, DependsOnSkillIds = "[5,7]" }
            };
            context.SkillNodes.AddRange(nodes);
            context.SaveChanges();

            // 4. Create Tasks
            var tasks = new List<EngineeringTask>
            {
                new EngineeringTask 
                { 
                    PhaseId = phases[0].Id, 
                    SkillNodeId = nodes[1].Id,
                    Title = "Implement Idempotent PUT Endpoint",
                    Goal = "Create a RESTful PUT endpoint for updating user profiles that ensures idempotency.",
                    Constraints = JsonSerializer.Serialize(new List<string> { "Return 200 OK for success", "Return 204 No Content if unchanged", "Use ETag for concurrency" }),
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "Check Repeated Writes", expected = "No duplicate DB entries" } }),
                    Difficulty = TaskDifficulty.Medium,
                    EstimatedMinutes = 45
                },
                new EngineeringTask 
                { 
                    PhaseId = phases[1].Id, 
                    SkillNodeId = nodes[2].Id,
                    Title = "N+1 Query Optimization",
                    Goal = "Refactor a data fetching service that suffers from the N+1 query problem.",
                    Constraints = JsonSerializer.Serialize(new List<string> { "Queries <= 2", "Memory < 50MB" }),
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "Count Queries", limit = 2 } }),
                    Difficulty = TaskDifficulty.Hard,
                    EstimatedMinutes = 60
                },
                new EngineeringTask 
                { 
                    PhaseId = phases[0].Id, 
                    SkillNodeId = nodes[4].Id,
                    Title = "Secure JWT Refresh Flow",
                    Goal = "Implement a refresh token rotation strategy to prevent replay attacks.",
                    Constraints = JsonSerializer.Serialize(new List<string> { "One-time use tokens", "Invalidate family on reuse" }),
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "Reused Token Invalidates All", expected = "All tokens in family revoked" } }),
                    Difficulty = TaskDifficulty.Hard,
                    EstimatedMinutes = 90
                },
                new EngineeringTask 
                { 
                    PhaseId = phases[2].Id, 
                    SkillNodeId = nodes[5].Id,
                    Title = "Distributed Locking with Redis",
                    Goal = "Implement a distributed lock to prevent double-processing of a payment event.",
                    Constraints = JsonSerializer.Serialize(new List<string> { "Lock TTL", "Owner-only release" }),
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "Race Condition Test", expected = "Only 1 process succeeds" } }),
                    Difficulty = TaskDifficulty.Hard,
                    EstimatedMinutes = 60
                },
                new EngineeringTask 
                { 
                    PhaseId = phases[2].Id, 
                    SkillNodeId = nodes[6].Id,
                    Title = "Dead Letter Queue Handling",
                    Goal = "Configure a consumer that gracefully handles poison messages using a DLQ.",
                    InputDescription = "A stream of JSON messages from a 'orders-queue'. Some messages have invalid 'orderId' formats (e.g., null or non-numeric).",
                    ExpectedOutputDescription = "Valid messages are processed; invalid messages are moved to 'orders-dlq' after 3 failed attempts with exponential backoff.",
                    Constraints = JsonSerializer.Serialize(new List<string> { "Exponential backoff", "Move to DLQ after 3 retries" }),
                    Hints = JsonSerializer.Serialize(new List<string> { "Use a try-catch block in the message handler.", "Check the retry count header in the message metadata." }),
                    ReferenceSolution = "public void HandleMessage(Message msg) {\n  try {\n    ProcessOrder(msg);\n  } catch (Exception ex) {\n    if (msg.RetryCount >= 3) MoveToDLQ(msg);\n    else throw; // trigger retry\n  }\n}",
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "DLQ Transition", expected = "Message exists in DLQ after 3 fails" } }),
                    Difficulty = TaskDifficulty.Medium,
                    EstimatedMinutes = 45
                },
                new EngineeringTask 
                { 
                    PhaseId = phases[0].Id, 
                    SkillNodeId = nodes[4].Id,
                    Title = "Rate Limiter by API Key",
                    Goal = "Implement a sliding window rate limiter for API keys.",
                    InputDescription = "HTTP request object containing an 'X-API-Key' header.",
                    ExpectedOutputDescription = "Allow requests within the key's tier limit (e.g., 100 req/min). Return 429 status code if limit is exceeded.",
                    Constraints = JsonSerializer.Serialize(new List<string> { "Tier-based limits", "429 Too Many Requests response" }),
                    Hints = JsonSerializer.Serialize(new List<string> { "Use Redis or an in-memory cache to store request timestamps.", "The sliding window requires removing timestamps older than 60 seconds." }),
                    ReferenceSolution = "public bool IsAllowed(string apiKey) {\n  var now = DateTime.UtcNow;\n  _cache.RemoveOlderThan(apiKey, now.AddMinutes(-1));\n  if (_cache.Count(apiKey) < GetLimit(apiKey)) {\n    _cache.Add(apiKey, now);\n    return true;\n  }\n  return false;\n}",
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "Exact Limit Enforcement", expected = "Request 101 returns 429" } }),
                    Difficulty = TaskDifficulty.Medium,
                    EstimatedMinutes = 60
                }
            };
            context.EngineeringTasks.AddRange(tasks);
            context.SaveChanges();
            }

            // PATCH: Ensure existing tasks have data if seeder didn't run
            var dlqTask = context.EngineeringTasks.FirstOrDefault(t => t.Title == "Dead Letter Queue Handling");
            if (dlqTask != null && string.IsNullOrEmpty(dlqTask.InputDescription))
            {
                dlqTask.InputDescription = "A stream of JSON messages from a 'orders-queue'. Some messages have invalid 'orderId' formats (e.g., null or non-numeric).";
                dlqTask.ExpectedOutputDescription = "Valid messages are processed; invalid messages are moved to 'orders-dlq' after 3 failed attempts with exponential backoff.";
                dlqTask.Hints = JsonSerializer.Serialize(new List<string> { "Use a try-catch block in the message handler.", "Check the retry count header in the message metadata." });
                dlqTask.ReferenceSolution = "public void HandleMessage(Message msg) {\n  try {\n    ProcessOrder(msg);\n  } catch (Exception ex) {\n    if (msg.RetryCount >= 3) MoveToDLQ(msg);\n    else throw; // trigger retry\n  }\n}";
            }

            var rateLimitTask = context.EngineeringTasks.FirstOrDefault(t => t.Title == "Rate Limiter by API Key");
            if (rateLimitTask != null && string.IsNullOrEmpty(rateLimitTask.InputDescription))
            {
                rateLimitTask.InputDescription = "HTTP request object containing an 'X-API-Key' header.";
                rateLimitTask.ExpectedOutputDescription = "Allow requests within the key's tier limit (e.g., 100 req/min). Return 429 status code if limit is exceeded.";
                rateLimitTask.Hints = JsonSerializer.Serialize(new List<string> { "Use Redis or an in-memory cache to store request timestamps.", "The sliding window requires removing timestamps older than 60 seconds." });
                rateLimitTask.ReferenceSolution = "public bool IsAllowed(string apiKey) {\n  var now = DateTime.UtcNow;\n  _cache.RemoveOlderThan(apiKey, now.AddMinutes(-1));\n  if (_cache.Count(apiKey) < GetLimit(apiKey)) {\n    _cache.Add(apiKey, now);\n    return true;\n  }\n  return false;\n}";
            }
            context.SaveChanges();

            // 5. Create Frontend Engineering Track
            if (!context.Tracks.Any(t => t.Slug == "frontend"))
            {
                var frontendTrack = new Track
                {
                    Name = "Frontend Architecture",
                    Slug = "frontend",
                    Description = "Build high-performance, accessible, and scalable user interfaces using modern frameworks.",
                    Overview = "From DOM fundamentals to Micro-frontends.",
                    EstimatedWeeks = 20,
                    Prerequisites = JsonSerializer.Serialize(new List<string> { "Basic JS", "CSS Grid/Flex" }),
                    OutcomeDescription = "Expert in React, Performance Optimization, and Design Systems.",
                    IconClass = "fas fa-desktop"
                };
                context.Tracks.Add(frontendTrack);
                context.SaveChanges();

                var frRoadmap = new Roadmap { TrackId = frontendTrack.Id };
                context.Roadmaps.Add(frRoadmap);
                context.SaveChanges();

                var frPhases = new List<TrackPhase>
                {
                    new TrackPhase { TrackId = frontendTrack.Id, RoadmapId = frRoadmap.Id, Title = "UI Foundations & Accessibility", Order = 1, Phase = PhaseType.Fundamentals, EstimatedWeeks = 4 },
                    new TrackPhase { TrackId = frontendTrack.Id, RoadmapId = frRoadmap.Id, Title = "Advanced State & Composition", Order = 2, Phase = PhaseType.Intermediate, EstimatedWeeks = 8 }
                };
                context.TrackPhases.AddRange(frPhases);
                context.SaveChanges();

                var frNodes = new List<SkillNode>
                {
                    new SkillNode { TrackId = frontendTrack.Id, PhaseId = frPhases[0].Id, Name = "Semantic HTML & A11y", Category = "Fundamentals", Order = 1 },
                    new SkillNode { TrackId = frontendTrack.Id, PhaseId = frPhases[0].Id, Name = "CSS Architecture (BEM/CSS-in-JS)", Category = "Fundamentals", Order = 2 },
                    new SkillNode { TrackId = frontendTrack.Id, PhaseId = frPhases[1].Id, Name = "React Composition Patterns", Category = "Intermediate", Order = 1 },
                    new SkillNode { TrackId = frontendTrack.Id, PhaseId = frPhases[1].Id, Name = "Frontend Performance (LCP/FID)", Category = "Intermediate", Order = 2 }
                };
                context.SkillNodes.AddRange(frNodes);
                context.SaveChanges();

                // 6. Create Frontend Tasks
                var frTasks = new List<EngineeringTask>
                {
                    new EngineeringTask 
                    { 
                        PhaseId = frPhases[0].Id, 
                        SkillNodeId = frNodes[0].Id,
                        Title = "Accessible Navigation Component",
                        Goal = "Build a keyboard-navigable dropdown menu that complies with WCAG 2.1 standards.",
                        InputDescription = "A basic HTML <ul> list of navigation links without any accessibility attributes.",
                        ExpectedOutputDescription = "A functional dropdown where 'Enter' opens the menu, 'Esc' closes it, and ARIA attributes (expanded, hidden) update dynamically.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "No jQuery", "Must pass Axe-core accessibility audit" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use 'aria-haspopup' and 'aria-expanded' on the toggle button.", "Listen for 'keydown' events specifically for the 'Escape' key." }),
                        ReferenceSolution = "const nav = document.querySelector('.nav');\nnav.addEventListener('keydown', (e) => {\n  if (e.key === 'Escape') closeMenu();\n});",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 45
                    },
                    new EngineeringTask 
                    { 
                        PhaseId = frPhases[1].Id, 
                        SkillNodeId = frNodes[2].Id,
                        Title = "React Higher-Order Component (HOC)",
                        Goal = "Implement a 'withAuth' HOC to protect private components from unauthorized access.",
                        InputDescription = "A simple 'Dashboard' component and a mock 'useAuth' hook.",
                        ExpectedOutputDescription = "The HOC should redirect to '/login' if the user is not authenticated, otherwise render the wrapped component.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Support static properties forwarding", "Handle display names correctly" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Remember to pass down all props using '{...props}'.", "Use 'useEffect' to check auth status on mount." }),
                        ReferenceSolution = "const withAuth = (Component) => {\n  return (props) => {\n    const { authenticated } = useAuth();\n    if (!authenticated) return <Redirect to='/login' />;\n    return <Component {...props} />;\n  };\n};",
                        Difficulty = TaskDifficulty.Hard,
                        EstimatedMinutes = 60
                    }
                };
                context.EngineeringTasks.AddRange(frTasks);
                context.SaveChanges();
            }

            // 7. Create Data Engineering Track
            if (!context.Tracks.Any(t => t.Slug == "data"))
            {
                var dataTrack = new Track
                {
                    Name = "Data Engineering",
                    Slug = "data",
                    Description = "Build large-scale data pipelines, warehouses, and analytics platforms.",
                    Overview = "From SQL optimization to Apache Spark and Hadoop.",
                    EstimatedWeeks = 26,
                    Prerequisites = JsonSerializer.Serialize(new List<string> { "Python", "SQL Basics" }),
                    OutcomeDescription = "Expert in Big Data architecture and ETL automation.",
                    IconClass = "fas fa-database"
                };
                context.Tracks.Add(dataTrack);
                context.SaveChanges();

                var dRoadmap = new Roadmap { TrackId = dataTrack.Id };
                context.Roadmaps.Add(dRoadmap);
                context.SaveChanges();

                var dPhases = new List<TrackPhase>
                {
                    new TrackPhase { TrackId = dataTrack.Id, RoadmapId = dRoadmap.Id, Title = "ETL & Data Warehousing", Order = 1, Phase = PhaseType.Fundamentals, EstimatedWeeks = 6 },
                    new TrackPhase { TrackId = dataTrack.Id, RoadmapId = dRoadmap.Id, Title = "Big Data & Stream Processing", Order = 2, Phase = PhaseType.Advanced, EstimatedWeeks = 10 }
                };
                context.TrackPhases.AddRange(dPhases);
                context.SaveChanges();

                var dNodes = new List<SkillNode>
                {
                    new SkillNode { TrackId = dataTrack.Id, PhaseId = dPhases[0].Id, Name = "Batch ETL Design", Category = "Fundamentals", Order = 1 },
                    new SkillNode { TrackId = dataTrack.Id, PhaseId = dPhases[0].Id, Name = "Data Modeling (Star Schema)", Category = "Fundamentals", Order = 2 },
                    new SkillNode { TrackId = dataTrack.Id, PhaseId = dPhases[1].Id, Name = "Apache Spark (PySpark)", Category = "Advanced", Order = 1 },
                    new SkillNode { TrackId = dataTrack.Id, PhaseId = dPhases[1].Id, Name = "Real-time Streaming (Kafka)", Category = "Advanced", Order = 2 }
                };
                context.SkillNodes.AddRange(dNodes);
                context.SaveChanges();

                // 8. Create Data Tasks
                var dTasks = new List<EngineeringTask>
                {
                    new EngineeringTask 
                    { 
                        PhaseId = dPhases[0].Id, 
                        SkillNodeId = dNodes[0].Id,
                        Title = "Idempotent Data Pipeline",
                        Goal = "Design an ETL process that can be safely re-run without creating duplicate records.",
                        InputDescription = "A batch of daily transaction logs in CSV format, potentially containing overlapping data from previous days.",
                        ExpectedOutputDescription = "An upsert logic that uses a unique 'transaction_id' to either insert new rows or update existing ones.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Zero duplicates in target table", "Handle null values gracefully" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use a staging table to perform a merge or 'ON CONFLICT' query.", "Consider using a checksum of the row if a natural ID isn't available." }),
                        ReferenceSolution = "INSERT INTO transactions (id, val) VALUES (?, ?) ON CONFLICT (id) DO UPDATE SET val = EXCLUDED.val;",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 60
                    },
                    new EngineeringTask 
                    { 
                        PhaseId = dPhases[1].Id, 
                        SkillNodeId = dNodes[2].Id,
                        Title = "PySpark Stream Aggregator",
                        Goal = "Implement a real-time aggregator using PySpark to count events per user window.",
                        InputDescription = "A JSON stream of user clicks with 'user_id' and 'timestamp'.",
                        ExpectedOutputDescription = "A 10-minute sliding window count of clicks per user, outputting to a console sink.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Window duration: 10 mins", "Slide duration: 5 mins" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use 'window()' function in PySpark Structured Streaming.", "Don't forget to define a watermark to handle late data." }),
                        ReferenceSolution = "df.withWatermark('timestamp', '10 minutes').groupBy(window('timestamp', '10 minutes', '5 minutes'), 'user_id').count()",
                        Difficulty = TaskDifficulty.Expert,
                        EstimatedMinutes = 120
                    }
                };
                context.EngineeringTasks.AddRange(dTasks);
                context.SaveChanges();
            }

            // 8. Create Soft Skills
            if (!context.SoftSkills.Any())
            {
                context.SoftSkills.AddRange(new List<SoftSkill>
                {
                    new SoftSkill { Title = "Technical Writing" },
                    new SoftSkill { Title = "Pair Programming" },
                    new SoftSkill { Title = "Conflict Resolution" },
                    new SoftSkill { Title = "Public Speaking" },
                    new SoftSkill { Title = "Time Management" }
                });
                context.SaveChanges();
            }

            // 9. Create Cybersecurity Track
            if (!context.Tracks.Any(t => t.Slug == "security"))
            {
                var securityTrack = new Track
                {
                    Name = "Offensive Security",
                    Slug = "security",
                    Description = "Learn the mindset of an attacker to build impenetrable systems.",
                    Overview = "From network security to zero-day vulnerability research.",
                    EstimatedWeeks = 30,
                    Prerequisites = JsonSerializer.Serialize(new List<string> { "Networking", "Linux Basics" }),
                    OutcomeDescription = "Expert in Penetration Testing and Secure Architecture.",
                    IconClass = "fas fa-user-secret"
                };
                context.Tracks.Add(securityTrack);
                context.SaveChanges();

                var sRoadmap = new Roadmap { TrackId = securityTrack.Id };
                context.Roadmaps.Add(sRoadmap);
                context.SaveChanges();

                var sPhases = new List<TrackPhase>
                {
                    new TrackPhase { TrackId = securityTrack.Id, RoadmapId = sRoadmap.Id, Title = "Reconnaissance & Exploitation", Order = 1, Phase = PhaseType.Fundamentals, EstimatedWeeks = 8 },
                    new TrackPhase { TrackId = securityTrack.Id, RoadmapId = sRoadmap.Id, Title = "Secure Development (DevSecOps)", Order = 2, Phase = PhaseType.Intermediate, EstimatedWeeks = 10 }
                };
                context.TrackPhases.AddRange(sPhases);
                context.SaveChanges();

                var sNodes = new List<SkillNode>
                {
                    new SkillNode { TrackId = securityTrack.Id, PhaseId = sPhases[0].Id, Name = "Network Recon & OSINT", Category = "Fundamentals", Order = 1 },
                    new SkillNode { TrackId = securityTrack.Id, PhaseId = sPhases[0].Id, Name = "Web Exploitation (OWASP Top 10)", Category = "Fundamentals", Order = 2 },
                    new SkillNode { TrackId = securityTrack.Id, PhaseId = sPhases[1].Id, Name = "Secure Coding Practices", Category = "Intermediate", Order = 1 },
                    new SkillNode { TrackId = securityTrack.Id, PhaseId = sPhases[1].Id, Name = "Infrastructure as Code Security", Category = "Intermediate", Order = 2 }
                };
                context.SkillNodes.AddRange(sNodes);
                context.SaveChanges();

                // 10. Create Security Tasks
                var sTasks = new List<EngineeringTask>
                {
                    new EngineeringTask 
                    { 
                        PhaseId = sPhases[0].Id, 
                        SkillNodeId = sNodes[1].Id,
                        Title = "SQL Injection Prevention",
                        Goal = "Fix a vulnerable login query that is susceptible to SQL injection attacks.",
                        InputDescription = "A raw string concatenation query: 'SELECT * FROM Users WHERE Username = \"' + user + '\" AND Password = \"' + pass + '\"'.",
                        ExpectedOutputDescription = "A refactored query using parameterized statements or an ORM that safely handles user input.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "No dynamic SQL", "Use SqlCommand Parameters or EF Core" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Never trust user input.", "Parameters are treated as literal values, not executable code." }),
                        ReferenceSolution = "var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 30
                    },
                    new EngineeringTask 
                    { 
                        PhaseId = sPhases[0].Id, 
                        SkillNodeId = sNodes[1].Id,
                        Title = "JWT Secret Brute Force",
                        Goal = "Identify and exploit a weak JWT secret to escalate privileges to 'admin'.",
                        InputDescription = "A standard JWT token with a weak signing secret like '123456'.",
                        ExpectedOutputDescription = "A new JWT token signed with the cracked secret that has 'role: admin' in its claims.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Cracking tool: hashcat or john", "Forged token must pass signature verification" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use a dictionary attack against the signature.", "Check jwt.io to analyze the token structure." }),
                        ReferenceSolution = "jwt sign --secret '123456' --payload '{\"sub\":\"user123\",\"role\":\"admin\"}'",
                        Difficulty = TaskDifficulty.Hard,
                        EstimatedMinutes = 90
                    }
                };
                context.EngineeringTasks.AddRange(sTasks);
                context.SaveChanges();
            }

            // Soft Skills Seeding
            if (!context.SoftSkills.Any())
            {
                var softSkills = new List<SoftSkill>
                {
                    new SoftSkill { Title = "Technical Communication", Description = "Ability to effectively communicate complex technical concepts to non-technical stakeholders." },
                    new SoftSkill { Title = "Agile Methodology", Description = "Understanding and active participation in Agile ceremonies and sprint planning." },
                    new SoftSkill { Title = "Code Review Etiquette", Description = "Providing and receiving constructive, respectful, and actionable code reviews." },
                    new SoftSkill { Title = "Mentorship & Coaching", Description = "Helping junior engineers level up through patient guidance and pair programming." },
                    new SoftSkill { Title = "System Design Brainstorming", Description = "Collaborating effectively during whiteboarding and architecture planning sessions." },
                    new SoftSkill { Title = "Conflict Resolution", Description = "Navigating technical disagreements with empathy and a focus on data-driven outcomes." }
                };
                context.SoftSkills.AddRange(softSkills);
                context.SaveChanges();
            }

            // 10. Create Mock Company & Job Posting
            if (!context.Companies.Any())
            {
                var company = new Company
                {
                    Name = "DevTech Solutions",
                    LogoUrl = "/img/logo.png",
                    Website = "https://devtech.com",
                    ContactEmail = "jobs@devtech.com",
                    Description = "Leading cloud infrastructure provider.",
                    IsVerified = true
                };
                context.Companies.Add(company);
                context.SaveChanges();

                var job = new JobPosting
                {
                    CompanyId = company.Id,
                    TrackId = context.Tracks.First(t => t.Slug == "backend").Id,
                    Title = "Senior Backend Engineer (Distributed Systems)",
                    Description = "We are looking for a backend expert to scale our message processing pipeline using RabbitMQ and Redis.",
                    RequiredSkillsJson = JsonSerializer.Serialize(new List<object> 
                    { 
                        new { SkillName = "Message Queues", MinScore = 80.0 },
                        new { SkillName = "Caching & Redis", MinScore = 75.0 }
                    }),
                    MinReadinessScore = 70.0,
                    Location = "San Francisco, CA",
                    IsRemote = true,
                    SalaryRange = "$120k - $160k",
                    IsActive = true
                };
                context.JobPostings.Add(job);

                var job2 = new JobPosting
                {
                    CompanyId = company.Id,
                    TrackId = context.Tracks.First(t => t.Slug == "frontend").Id,
                    Title = "Design System Architect",
                    Description = "Help us build our next-generation enterprise design system using React and styled-components.",
                    RequiredSkillsJson = JsonSerializer.Serialize(new List<object> 
                    { 
                        new { SkillName = "React Composition Patterns", MinScore = 85.0 },
                        new { SkillName = "Semantic HTML & A11y", MinScore = 90.0 }
                    }),
                    MinReadinessScore = 75.0,
                    Location = "New York, NY",
                    IsRemote = true,
                    SalaryRange = "$130k - $180k",
                    IsActive = true
                };
                context.JobPostings.Add(job2);
                context.SaveChanges();
            }

            // 11. ROBUST TASK SEEDING: Ensure all tasks exist even if tracks were already seeded
            SeedEngineeringTasks(context);
        }

        private static void SeedEngineeringTasks(ApplicationDbContext context)
        {
            // Frontend Tasks
            var frTrack = context.Tracks.FirstOrDefault(t => t.Slug == "frontend");
            if (frTrack != null)
            {
                var a11yNode = context.SkillNodes.FirstOrDefault(n => n.Name == "Semantic HTML & A11y" && n.TrackId == frTrack.Id);
                if (a11yNode != null && !context.EngineeringTasks.Any(t => t.Title == "Accessible Navigation Component"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = a11yNode.PhaseId.Value, 
                        SkillNodeId = a11yNode.Id,
                        TrackId = frTrack.Id,
                        Title = "Accessible Navigation Component",
                        Goal = "Build a keyboard-navigable dropdown menu that complies with WCAG 2.1 standards.",
                        InputDescription = "A basic HTML <ul> list of navigation links without any accessibility attributes.",
                        ExpectedOutputDescription = "A functional dropdown where 'Enter' opens the menu, 'Esc' closes it, and ARIA attributes (expanded, hidden) update dynamically.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "No jQuery", "Must pass Axe-core accessibility audit" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use 'aria-haspopup' and 'aria-expanded' on the toggle button.", "Listen for 'keydown' events specifically for the 'Escape' key." }),
                        ReferenceSolution = "const nav = document.querySelector('.nav');\nnav.addEventListener('keydown', (e) => {\n  if (e.key === 'Escape') closeMenu();\n});",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 45
                    });
                }

                var hocNode = context.SkillNodes.FirstOrDefault(n => n.Name == "React Composition Patterns" && n.TrackId == frTrack.Id);
                if (hocNode != null && !context.EngineeringTasks.Any(t => t.Title == "React Higher-Order Component (HOC)"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = hocNode.PhaseId.Value, 
                        SkillNodeId = hocNode.Id,
                        TrackId = frTrack.Id,
                        Title = "React Higher-Order Component (HOC)",
                        Goal = "Implement a 'withAuth' HOC to protect private components from unauthorized access.",
                        InputDescription = "A simple 'Dashboard' component and a mock 'useAuth' hook.",
                        ExpectedOutputDescription = "The HOC should redirect to '/login' if the user is not authenticated, otherwise render the wrapped component.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Support static properties forwarding", "Handle display names correctly" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Remember to pass down all props using '{...props}'.", "Use 'useEffect' to check auth status on mount." }),
                        ReferenceSolution = "const withAuth = (Component) => {\n  return (props) => {\n    const { authenticated } = useAuth();\n    if (!authenticated) return <Redirect to='/login' />;\n    return <Component {...props} />;\n  };\n};",
                        Difficulty = TaskDifficulty.Hard,
                        EstimatedMinutes = 60
                    });
                }

                var cssNode = context.SkillNodes.FirstOrDefault(n => n.Name == "CSS Architecture (BEM/CSS-in-JS)" && n.TrackId == frTrack.Id);
                if (cssNode != null && !context.EngineeringTasks.Any(t => t.Title == "BEM Refactoring Challenge"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = cssNode.PhaseId.Value, 
                        SkillNodeId = cssNode.Id,
                        TrackId = frTrack.Id,
                        Title = "BEM Refactoring Challenge",
                        Goal = "Refactor a messy CSS file into a clean, modular BEM (Block Element Modifier) structure.",
                        InputDescription = "A single .css file with nested selectors and vague class names like .content .btn-active.",
                        ExpectedOutputDescription = "A set of BEM classes (e.g., .card, .card__button--primary) that eliminate specificity issues.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "No ID selectors", "Max nesting depth: 0" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use '__' for elements and '--' for modifiers.", "Focus on making components independent." }),
                        ReferenceSolution = ".card { ... }\n.card__title { ... }\n.card__title--large { ... }",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 30
                    });
                }
            }

            // Data Tasks
            var dTrack = context.Tracks.FirstOrDefault(t => t.Slug == "data");
            if (dTrack != null)
            {
                var etlNode = context.SkillNodes.FirstOrDefault(n => n.Name == "Batch ETL Design" && n.TrackId == dTrack.Id);
                if (etlNode != null && !context.EngineeringTasks.Any(t => t.Title == "Idempotent Data Pipeline"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = etlNode.PhaseId.Value, 
                        SkillNodeId = etlNode.Id,
                        TrackId = dTrack.Id,
                        Title = "Idempotent Data Pipeline",
                        Goal = "Design an ETL process that can be safely re-run without creating duplicate records.",
                        InputDescription = "A batch of daily transaction logs in CSV format, potentially containing overlapping data from previous days.",
                        ExpectedOutputDescription = "An upsert logic that uses a unique 'transaction_id' to either insert new rows or update existing ones.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Zero duplicates in target table", "Handle null values gracefully" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use a staging table to perform a merge or 'ON CONFLICT' query.", "Consider using a checksum of the row if a natural ID isn't available." }),
                        ReferenceSolution = "INSERT INTO transactions (id, val) VALUES (?, ?) ON CONFLICT (id) DO UPDATE SET val = EXCLUDED.val;",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 60
                    });
                }

                var sparkNode = context.SkillNodes.FirstOrDefault(n => n.Name == "Apache Spark (PySpark)" && n.TrackId == dTrack.Id);
                if (sparkNode != null && !context.EngineeringTasks.Any(t => t.Title == "PySpark Stream Aggregator"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = sparkNode.PhaseId.Value, 
                        SkillNodeId = sparkNode.Id,
                        TrackId = dTrack.Id,
                        Title = "PySpark Stream Aggregator",
                        Goal = "Implement a real-time aggregator using PySpark to count events per user window.",
                        InputDescription = "A JSON stream of user clicks with 'user_id' and 'timestamp'.",
                        ExpectedOutputDescription = "A 10-minute sliding window count of clicks per user, outputting to a console sink.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Window duration: 10 mins", "Slide duration: 5 mins" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use 'window()' function in PySpark Structured Streaming.", "Don't forget to define a watermark to handle late data." }),
                        ReferenceSolution = "df.withWatermark('timestamp', '10 minutes').groupBy(window('timestamp', '10 minutes', '5 minutes'), 'user_id').count()",
                        Difficulty = TaskDifficulty.Expert,
                        EstimatedMinutes = 120
                    });
                }

                var modelingNode = context.SkillNodes.FirstOrDefault(n => n.Name == "Data Modeling (Star Schema)" && n.TrackId == dTrack.Id);
                if (modelingNode != null && !context.EngineeringTasks.Any(t => t.Title == "Star Schema Implementation"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = modelingNode.PhaseId.Value, 
                        SkillNodeId = modelingNode.Id,
                        TrackId = dTrack.Id,
                        Title = "Star Schema Implementation",
                        Goal = "Convert a normalized OLTP schema into a denormalized Star Schema for analytics.",
                        InputDescription = "Tables for Orders, Users, Products, and Categories in 3NF.",
                        ExpectedOutputDescription = "A Fact_Orders table surrounded by Dim_Users, Dim_Products, and Dim_Date tables.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Use Surrogate Keys", "Implement a Date Dimension" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Facts are quantitative; Dimensions are qualitative.", "Denormalize hierarchy like Category into Dim_Products." }),
                        ReferenceSolution = "CREATE TABLE Fact_Sales (sale_key INT PRIMARY KEY, product_key INT, user_key INT, amount DECIMAL);",
                        Difficulty = TaskDifficulty.Hard,
                        EstimatedMinutes = 90
                    });
                }

                var kafkaNode = context.SkillNodes.FirstOrDefault(n => n.Name == "Real-time Streaming (Kafka)" && n.TrackId == dTrack.Id);
                if (kafkaNode != null && !context.EngineeringTasks.Any(t => t.Title == "Kafka Stream Filter"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = kafkaNode.PhaseId.Value, 
                        SkillNodeId = kafkaNode.Id,
                        TrackId = dTrack.Id,
                        Title = "Kafka Stream Filter",
                        Goal = "Build a Kafka Streams processor to filter out 'test' events from a production topic.",
                        InputDescription = "A Kafka topic 'user-activity' containing JSON events with a 'type' field.",
                        ExpectedOutputDescription = "Filtered events forwarded to 'filtered-activity' topic; 'type: test' events dropped.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Use KStream API", "Handle serialization errors" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use the .filter() method on the KStream object.", "Check the Serdes for JSON conversion." }),
                        ReferenceSolution = "builder.stream('input').filter((k, v) => !v.isTest()).to('output');",
                        Difficulty = TaskDifficulty.Hard,
                        EstimatedMinutes = 60
                    });
                }
            }

            // Security Tasks
            var sTrack = context.Tracks.FirstOrDefault(t => t.Slug == "security");
            if (sTrack != null)
            {
                var webNode = context.SkillNodes.FirstOrDefault(n => n.Name == "Web Exploitation (OWASP Top 10)" && n.TrackId == sTrack.Id);
                if (webNode != null && !context.EngineeringTasks.Any(t => t.Title == "SQL Injection Prevention"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = webNode.PhaseId.Value, 
                        SkillNodeId = webNode.Id,
                        TrackId = sTrack.Id,
                        Title = "SQL Injection Prevention",
                        Goal = "Fix a vulnerable login query that is susceptible to SQL injection attacks.",
                        InputDescription = "A raw string concatenation query: 'SELECT * FROM Users WHERE Username = \"' + user + '\" AND Password = \"' + pass + '\"'.",
                        ExpectedOutputDescription = "A refactored query using parameterized statements or an ORM that safely handles user input.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "No dynamic SQL", "Use SqlCommand Parameters or EF Core" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Never trust user input.", "Parameters are treated as literal values, not executable code." }),
                        ReferenceSolution = "var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 30
                    });
                }

                if (webNode != null && !context.EngineeringTasks.Any(t => t.Title == "JWT Secret Brute Force"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = webNode.PhaseId.Value, 
                        SkillNodeId = webNode.Id,
                        TrackId = sTrack.Id,
                        Title = "JWT Secret Brute Force",
                        Goal = "Identify and exploit a weak JWT secret to escalate privileges to 'admin'.",
                        InputDescription = "A standard JWT token with a weak signing secret like '123456'.",
                        ExpectedOutputDescription = "A new JWT token signed with the cracked secret that has 'role: admin' in its claims.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Cracking tool: hashcat or john", "Forged token must pass signature verification" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Use a dictionary attack against the signature.", "Check jwt.io to analyze the token structure." }),
                        ReferenceSolution = "jwt sign --secret '123456' --payload '{\"sub\":\"user123\",\"role\":\"admin\"}'",
                        Difficulty = TaskDifficulty.Hard,
                        EstimatedMinutes = 90
                    });
                }

                if (webNode != null && !context.EngineeringTasks.Any(t => t.Title == "XSS Sanitization Filter"))
                {
                    context.EngineeringTasks.Add(new EngineeringTask 
                    { 
                        PhaseId = webNode.PhaseId.Value, 
                        SkillNodeId = webNode.Id,
                        TrackId = sTrack.Id,
                        Title = "XSS Sanitization Filter",
                        Goal = "Implement a middleware to sanitize user-generated HTML to prevent Cross-Site Scripting.",
                        InputDescription = "A string containing potentially malicious scripts: '<script>alert(1)</script>Hello'.",
                        ExpectedOutputDescription = "A sanitized string: '&lt;script&gt;alert(1)&lt;/script&gt;Hello' or stripped tags.",
                        Constraints = JsonSerializer.Serialize(new List<string> { "Use a known library like HtmlSanitizer", "Support custom allow-lists" }),
                        Hints = JsonSerializer.Serialize(new List<string> { "Encode output if possible, sanitize only if you must render HTML.", "Blacklisting tags is never enough; use a whitelist approach." }),
                        ReferenceSolution = "var sanitizer = new HtmlSanitizer();\nvar result = sanitizer.Sanitize(htmlInput);",
                        Difficulty = TaskDifficulty.Medium,
                        EstimatedMinutes = 45
                    });
                }
            }

            context.SaveChanges();
        }

        private static void SeedMarketSignals(ApplicationDbContext context)
        {
            if (context.MarketSkillSignals.Any()) return;

            var signals = new List<MarketSkillSignal>
            {
                // Backend Signals
                new MarketSkillSignal { SkillName = "RESTful API Design", TrackSlug = "backend", FrequencyScore = 95, TrendDirection = TrendDirection.Stable, Source = "LinkedIn Jobs" },
                new MarketSkillSignal { SkillName = "Microservices Architecture", TrackSlug = "backend", FrequencyScore = 88, TrendDirection = TrendDirection.Rising, Source = "Indeed" },
                new MarketSkillSignal { SkillName = "Distributed Systems", TrackSlug = "backend", FrequencyScore = 82, TrendDirection = TrendDirection.Rising, Source = "StackOverflow Trends" },
                new MarketSkillSignal { SkillName = "SQL & Relational Design", TrackSlug = "backend", FrequencyScore = 92, TrendDirection = TrendDirection.Stable, Source = "Indeed" },
                new MarketSkillSignal { SkillName = "Caching & Redis", TrackSlug = "backend", FrequencyScore = 75, TrendDirection = TrendDirection.Rising, Source = "GitHub Discussions" },
                
                // Frontend Signals
                new MarketSkillSignal { SkillName = "React Composition Patterns", TrackSlug = "frontend", FrequencyScore = 96, TrendDirection = TrendDirection.Stable, Source = "LinkedIn Jobs" },
                new MarketSkillSignal { SkillName = "Semantic HTML & A11y", TrackSlug = "frontend", FrequencyScore = 85, TrendDirection = TrendDirection.Rising, Source = "W3C Standards" },
                new MarketSkillSignal { SkillName = "Frontend Performance", TrackSlug = "frontend", FrequencyScore = 80, TrendDirection = TrendDirection.Rising, Source = "Indeed" },
                
                // Data Signals
                new MarketSkillSignal { SkillName = "Apache Spark (PySpark)", TrackSlug = "data", FrequencyScore = 89, TrendDirection = TrendDirection.Rising, Source = "Indeed" },
                new MarketSkillSignal { SkillName = "Data Modeling (Star Schema)", TrackSlug = "data", FrequencyScore = 91, TrendDirection = TrendDirection.Stable, Source = "LinkedIn Jobs" },
                new MarketSkillSignal { SkillName = "Real-time Streaming (Kafka)", TrackSlug = "data", FrequencyScore = 84, TrendDirection = TrendDirection.Rising, Source = "GitHub Trends" },
                
                // Security Signals
                new MarketSkillSignal { SkillName = "Web Exploitation (OWASP Top 10)", TrackSlug = "security", FrequencyScore = 94, TrendDirection = TrendDirection.Rising, Source = "OWASP Reports" },
                new MarketSkillSignal { SkillName = "Secure Coding Practices", TrackSlug = "security", FrequencyScore = 88, TrendDirection = TrendDirection.Stable, Source = "LinkedIn Jobs" }
            };

            context.MarketSkillSignals.AddRange(signals);
            context.SaveChanges();
        }

        private static void SeedProjects(ApplicationDbContext context)
        {
            if (context.DevProjects.Any()) return;

            var backendTrack = context.Tracks.FirstOrDefault(t => t.Slug == "backend");
            var frontendTrack = context.Tracks.FirstOrDefault(t => t.Slug == "frontend");
            var dataTrack = context.Tracks.FirstOrDefault(t => t.Slug == "data");

            var projects = new List<DevProject>();

            if (backendTrack != null)
            {
                projects.Add(new DevProject
                {
                    TrackId = backendTrack.Id,
                    Title = "Enterprise E-Commerce API",
                    ProblemStatement = "Build a high-performance, scalable API for a global e-commerce platform that handles peak loads of 10,000 requests per second.",
                    TechStackJson = JsonSerializer.Serialize(new List<string> { ".NET Core", "Redis", "PostgreSQL", "RabbitMQ" }),
                    FeaturesJson = JsonSerializer.Serialize(new List<string> { "Distributed Caching", "Event-driven architecture", "Secure Checkout Flow", "Inventory Management" }),
                    DifficultyTier = ProjectTier.Advanced,
                    DurationDays = 21
                });
            }

            if (frontendTrack != null)
            {
                projects.Add(new DevProject
                {
                    TrackId = frontendTrack.Id,
                    Title = "Modular Design System",
                    ProblemStatement = "Develop a comprehensive, themeable design system and component library that supports accessibility and multiple brand identities.",
                    TechStackJson = JsonSerializer.Serialize(new List<string> { "React", "TypeScript", "Storybook", "Styled-components" }),
                    FeaturesJson = JsonSerializer.Serialize(new List<string> { "WCAG 2.1 Compliance", "Component playground", "Automated visual testing", "Dark/Light mode support" }),
                    DifficultyTier = ProjectTier.Intermediate,
                    DurationDays = 14
                });
            }

            if (dataTrack != null)
            {
                projects.Add(new DevProject
                {
                    TrackId = dataTrack.Id,
                    Title = "Real-time Analytics Dashboard",
                    ProblemStatement = "Design a data architecture that processes clickstream events in real-time to provide sub-second latency analytics dashboards.",
                    TechStackJson = JsonSerializer.Serialize(new List<string> { "PySpark", "Kafka", "ClickHouse", "Grafana" }),
                    FeaturesJson = JsonSerializer.Serialize(new List<string> { "Sliding window aggregations", "Anomaly detection", "Data visualization", "Fault-tolerant processing" }),
                    DifficultyTier = ProjectTier.Advanced,
                    DurationDays = 30
                });
            }

            context.DevProjects.AddRange(projects);
            context.SaveChanges();
        }
    }
}