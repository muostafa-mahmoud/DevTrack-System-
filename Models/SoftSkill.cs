using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class SoftSkill
    {
        public int Id { get; set; }
        public string Title { get; set; }
        
        public virtual ICollection<UserSoftSkill> UserSoftSkills { get; set; } = new List<UserSoftSkill>();
    }
}
