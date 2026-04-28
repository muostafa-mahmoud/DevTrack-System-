namespace DevTrackSystem.Models
{
    public class Project
    {
        public int Id { get; set; }
        public int RoadmapId { get; set; }
        public string Title { get; set; }
        public string SubmissionUrl { get; set; }
        public bool IsSubmitted { get; set; }

        public virtual Roadmap Roadmap { get; set; }
    }
}