namespace DevTrackSystem.Models
{
    public class SurveyAnswer
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}
