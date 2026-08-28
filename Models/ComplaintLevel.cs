// Register Complaint screen - Category dropdown ke liye
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaint_levels")]
    public class ComplaintLevel
    {
        [Key]
        public int LevelId { get; set; }

        [Required]
        [MaxLength(100)]
        public string LevelName { get; set; } // Internet, Lab, Canteen, Transport

        [MaxLength(255)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}