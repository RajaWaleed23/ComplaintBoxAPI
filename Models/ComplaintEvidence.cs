// Register Complaint - Add Image ke liye
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaint_evidence")]
    public class ComplaintEvidence
    {
        [Key]
        public int EvidenceId { get; set; }

        public int ComplaintId { get; set; }

        [MaxLength(255)]
        public string FileName { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]  // ← yeh change karo
        public string FilePath { get; set; }

        [MaxLength(50)]
        public string FileType { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        [ForeignKey("ComplaintId")]
        public Complaint Complaint { get; set; }
    }
}