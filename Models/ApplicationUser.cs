using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ICollection<SurveyAnswer> SurveyAnswers { get; set; } = new List<SurveyAnswer>();
        public virtual ICollection<UserTrack> UserTracks { get; set; } = new List<UserTrack>();
        public virtual ICollection<UserSoftSkill> UserSoftSkills { get; set; } = new List<UserSoftSkill>();
        public double CompletionPercentage { get; set; }
        
        public int? SelectedTrackId { get; set; }
        public virtual Track? SelectedTrack { get; set; }
    }
}
