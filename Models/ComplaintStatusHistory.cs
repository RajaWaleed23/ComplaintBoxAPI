// Complaint Detail - Status Timeline ke liye
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaint_status_history")]
    public class ComplaintStatusHistory
    {
        [Key]
        public int HistoryId { get; set; }

        public int ComplaintId { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }

        public string Comments { get; set; }

        // Kisne yeh action kiya
        public int ActionByUserId { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.Now;

        [ForeignKey("ComplaintId")]
        public Complaint Complaint { get; set; }

        [ForeignKey("ActionByUserId")]
        public User ActionByUser { get; set; }
    }
}