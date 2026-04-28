namespace DevTrackSystem.Models
{
    public class UserSoftSkill
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int SoftSkillId { get; set; }
        public bool IsCompleted { get; set; }

        public virtual ApplicationUser User { get; set; }
        public virtual SoftSkill SoftSkill { get; set; }
    }
}
