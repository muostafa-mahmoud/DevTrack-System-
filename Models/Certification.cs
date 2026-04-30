using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevTrackSystem.Models
{
    public class Certification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [Required]
        public int TrackId { get; set; }

        [ForeignKey("TrackId")]
        public virtual Track Track { get; set; }

        [Required]
        public string CertificateId { get; set; } // Format: DT-XXXX-XXXX

        [Required]
        public DateTime IssuedAt { get; set; }

        public bool IsVerified { get; set; }

        public string MetadataJson { get; set; } // JSON: { "readiness_score": 92.5, "tasks_completed": 45, "level": "Senior" }
    }
}
