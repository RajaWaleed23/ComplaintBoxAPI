// View Complaints + Complaint Detail screens ke liye
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaints")]
    public class Complaint
    {
        [Key]
        public int ComplaintId { get; set; }

        // Auto generated - C001, C002
        [MaxLength(20)]
        public string ComplaintNumber { get; set; }

        // Konse student ne submit kiya
        public int UserId { get; set; }

        // Category - Internet, Lab etc
        public int LevelId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [MaxLength(200)]
        public string Location { get; set; }

        public DateTime? IncidentDate { get; set; }

        // submitted, under_review, resolved, rejected
        [MaxLength(20)]
        public string CurrentStatus { get; set; } = "submitted";

        // low, medium, high, critical
        [MaxLength(20)]
        public string Priority { get; set; } = "medium";

        // Konsi committee ko assign hua
        public int? AssignedCommitteeId { get; set; }

        public bool IsAnonymous { get; set; } = false;

        public DateTime ReportedDate { get; set; } = DateTime.Now;

        public DateTime? ClosureDate { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("LevelId")]
        public ComplaintLevel Level { get; set; }

        [ForeignKey("AssignedCommitteeId")]
        public Committee AssignedCommittee { get; set; }

        // SubLevel - nullable kyunki purani complaints mein nahi hoga
        public int? SubLevelId { get; set; }

        [ForeignKey("SubLevelId")]
        public ComplaintSubLevel? SubLevel { get; set; }

    }
}