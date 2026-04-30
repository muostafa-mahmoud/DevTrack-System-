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
            PatchSchema(context);

            if (context.Tracks.Any(t => t.Slug == "backend"))
            {
                return; // Backend track already exists
            }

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
                    Constraints = JsonSerializer.Serialize(new List<string> { "Exponential backoff", "Move to DLQ after 3 retries" }),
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
                    Constraints = JsonSerializer.Serialize(new List<string> { "Tier-based limits", "429 Too Many Requests response" }),
                    HiddenTests = JsonSerializer.Serialize(new List<object> { new { test = "Exact Limit Enforcement", expected = "Request 101 returns 429" } }),
                    Difficulty = TaskDifficulty.Medium,
                    EstimatedMinutes = 60
                }
            };
            context.EngineeringTasks.AddRange(tasks);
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
                    TrackId = backendTrack.Id,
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
        }

        private static void PatchSchema(ApplicationDbContext context)
        {
            using (var command = context.Database.GetDbConnection().CreateCommand())
            {
                context.Database.OpenConnection();
                
                // Patch AspNetUsers
                command.CommandText = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AspNetUsers') AND name = 'SelectedTrackId') " +
                                     "ALTER TABLE AspNetUsers ADD SelectedTrackId INT NULL;";
                command.ExecuteNonQuery();

                // Patch EngineeringTasks
                command.CommandText = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('EngineeringTasks') AND name = 'TrackId') " +
                                     "ALTER TABLE EngineeringTasks ADD TrackId INT NULL;";
                command.ExecuteNonQuery();

                // Patch DevProjects (DurationDays)
                command.CommandText = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('DevProjects') AND name = 'DurationDays') " +
                                     "ALTER TABLE DevProjects ADD DurationDays INT NOT NULL DEFAULT 14;";
                command.ExecuteNonQuery();

                // Also try 'Projects' just in case TPT/Tpc was used or manual table naming
                command.CommandText = "IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects') AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Projects') AND name = 'DurationDays') " +
                                     "ALTER TABLE Projects ADD DurationDays INT NOT NULL DEFAULT 14;";
                command.ExecuteNonQuery();

                // Patch ProjectSubmissions (ProofUrl, IsLate)
                command.CommandText = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ProjectSubmissions') AND name = 'ProofUrl') " +
                                     "ALTER TABLE ProjectSubmissions ADD ProofUrl NVARCHAR(MAX) NULL;";
                command.ExecuteNonQuery();

                command.CommandText = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ProjectSubmissions') AND name = 'IsLate') " +
                                     "ALTER TABLE ProjectSubmissions ADD IsLate BIT NOT NULL DEFAULT 0;";
                command.ExecuteNonQuery();
            }
        }
    }
}