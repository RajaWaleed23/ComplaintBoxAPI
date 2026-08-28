using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintBoxAPI.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string Password { get; set; }

        [MaxLength(50)]
        public string? FirstName { get; set; }

        [MaxLength(50)]
        public string? LastName { get; set; }

        // student, teacher, committee_member, admin
        [MaxLength(20)]
        public string? UserType { get; set; }

        // Student ka ID jaise 2022-ARID-0234
        [MaxLength(20)]
        public string? RegistrationNumber { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(15)] 
        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsCommitteeMember { get; set; } = false; // ← add karo


        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}