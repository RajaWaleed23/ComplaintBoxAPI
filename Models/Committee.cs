using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ComplaintBoxAPI.Models
{
    [Table("committees")]
    public class Committee
    {
        [Key]
        public int CommitteeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CommitteeName { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? LevelId { get; set; }   // ← add karo
        public int? UserId { get; set; }    // ← add karo

        // ← YEH DO ADD KARO - Navigation Properties
        [ForeignKey("LevelId")]
        public ComplaintLevel? Level { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }



    }
}

// Add-Migration AddCategoryToCommittee
// Update - Database