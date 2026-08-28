using ComplaintBoxAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ComplaintBoxAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ComplaintLevel> ComplaintLevels { get; set; }
        public DbSet<Committee> Committees { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintEvidence> ComplaintEvidences { get; set; }
        public DbSet<ComplaintInvolvedStudent> ComplaintInvolvedStudents { get; set; }
        public DbSet<ComplaintStatusHistory> ComplaintStatusHistories { get; set; }
        public DbSet<ComplaintFeedback> ComplaintFeedbacks { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ComplaintSubLevel> ComplaintSubLevels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Complaint ki multiple FKs hain - delete behavior fix
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.AssignedCommittee)
                .WithMany()
                .HasForeignKey(c => c.AssignedCommitteeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ComplaintStatusHistory>()
                .HasOne(h => h.ActionByUser)
                .WithMany()
                .HasForeignKey(h => h.ActionByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ComplaintFeedback>()
                .HasOne(f => f.GivenByUser)
                .WithMany()
                .HasForeignKey(f => f.GivenByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}