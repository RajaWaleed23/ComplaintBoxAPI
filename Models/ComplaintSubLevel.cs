using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("complaint_sub_levels")]
    public class ComplaintSubLevel
    {
        [Key]
        public int SubLevelId { get; set; }
        public int LevelId { get; set; }
        [MaxLength(100)]
        public string SubLevelName { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public string Priority { get; set; } = "medium"; // ← ADD

        public bool IsActive { get; set; } = true;

        [ForeignKey("LevelId")]
        public ComplaintLevel Level { get; set; }
    }
}
// dotnet ef migrations add AddLevelAndUserToCommittee


// dotnet ef database update

// kisi bi file ki migration file ma neeche waly 2 block according to their field 

// migrationBuilder.AddColumn<int>(
//     name: "LevelId",
//     table: "committees",
//     type: "int",
//     nullable: true);

// migrationBuilder.AddColumn<int>(
//     name: "UserId",
//     table: "committees",
//     type: "int",
//     nullable: true);
