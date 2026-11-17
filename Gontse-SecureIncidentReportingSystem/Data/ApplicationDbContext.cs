
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Models;

namespace SecureIncidentReportingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<IncidentAssignment> IncidentAssignments { get; set; }
        public DbSet<Evidence> Evidences { get; set; }
        public DbSet<IncidentHistory> IncidentHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Incident relationships
            modelBuilder.Entity<Incident>()
                .HasOne(i => i.Category)
                .WithMany()
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Incident>()
                .HasOne(i => i.ReportedByEmployee)
                .WithMany()
                .HasForeignKey(i => i.ReportedByEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assignment relationships
            modelBuilder.Entity<IncidentAssignment>()
                .HasOne(a => a.AssignedEmployee)
                .WithMany()
                .HasForeignKey(a => a.AssignedToEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IncidentAssignment>()
                .HasOne(a => a.AssigningEmployee)
                .WithMany()
                .HasForeignKey(a => a.AssignedByEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Evidence relationships
            modelBuilder.Entity<Evidence>()
                .HasOne(e => e.UploadedByEmployee)
                .WithMany()
                .HasForeignKey(e => e.UploadedByEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Incident history relationships
            modelBuilder.Entity<IncidentHistory>()
                .HasOne(h => h.Employee)
                .WithMany()
                .HasForeignKey(h => h.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
