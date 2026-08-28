// Complaint Detail - Committee Feedback ke liye
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaint_feedback")]
    public class ComplaintFeedback
    {
        [Key]
        public int FeedbackId { get; set; }

        public int ComplaintId { get; set; }

        public int? Rating { get; set; } // 1-5

        public string FeedbackText { get; set; }

        // Committee member jisne feedback diya
        public int GivenByUserId { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        [ForeignKey("ComplaintId")]
        public Complaint Complaint { get; set; }

        [ForeignKey("GivenByUserId")]
        public User GivenByUser { get; set; }
    }
}