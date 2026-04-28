using System.Linq;
using DevTrackSystem.Models;

namespace DevTrackSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Projects.Any())
            {
                return;   // DB has been fully seeded with projects
            }
            
            if (!context.Tracks.Any())
            {
                var tracks = new Track[]
                {
                    new Track{Name="Frontend Developer", Description="Focus on building user interfaces, visual layouts, and client-side logic using HTML, CSS, JavaScript and frameworks like React or Angular."},
                    new Track{Name="Backend Developer", Description="Focus on server-side logic, databases, APIs, and architecture using languages like C#, Java, Python, or Node.js."},
                    new Track{Name="Data Scientist", Description="Focus on analyzing large datasets, building machine learning models, and finding patterns in data using Python, R, and SQL."}
                };
                foreach (Track t in tracks)
                {
                    context.Tracks.Add(t);
                }
                context.SaveChanges();
            }

            // Ensure roadmaps exist
            if (!context.Roadmaps.Any())
            {
                foreach(var t in context.Tracks.ToList())
                {
                    var roadmap = new Roadmap { TrackId = t.Id };
                    context.Roadmaps.Add(roadmap);
                    context.SaveChanges();
                    
                    var milestone1 = new Milestone { RoadmapId = roadmap.Id, Title = "Fundamentals", Order = 1 };
                    var milestone2 = new Milestone { RoadmapId = roadmap.Id, Title = "Advanced Concepts", Order = 2 };
                    context.Milestones.AddRange(milestone1, milestone2);
                    context.SaveChanges();
                }
            }

            // Ensure projects exist
            if (!context.Projects.Any())
            {
                foreach(var r in context.Roadmaps.ToList())
                {
                    var project = new Project { RoadmapId = r.Id, Title = "Final Capstone Project", SubmissionUrl = "", IsSubmitted = false };
                    context.Projects.Add(project);
                }
                context.SaveChanges();
            }


        }
    }
}