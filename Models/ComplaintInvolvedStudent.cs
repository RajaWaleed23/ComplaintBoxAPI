// Register Complaint - Involved Student field ke liye
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaint_involved_students")]
    public class ComplaintInvolvedStudent
    {
        [Key]
        public int InvolvedId { get; set; }

        public int ComplaintId { get; set; }

        // Involved student ka registration number
        [MaxLength(20)]
        public string RegistrationNumber { get; set; }

        [MaxLength(100)]
        public string StudentName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("ComplaintId")]
        public Complaint Complaint { get; set; }
    }
}