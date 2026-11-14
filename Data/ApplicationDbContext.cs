
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.Enums;

namespace SecureIncidentReportingSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Incident> Incidents => Set<Incident>();

        public DbSet<IncidentCategory> IncidentCategories =>
            Set<IncidentCategory>();

        public DbSet<CaseAssignment> CaseAssignments =>
            Set<CaseAssignment>();

        public DbSet<CaseUpdate> CaseUpdates => Set<CaseUpdate>();

        public DbSet<Evidence> Evidence => Set<Evidence>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Incident configuration
            builder.Entity<Incident>(entity =>
            {
                entity.HasIndex(i => i.ReferenceNumber).IsUnique();

                entity.Property(i => i.ReferenceNumber)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(i => i.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(i => i.Description)
                    .IsRequired();

                entity.Property(i => i.Severity)
                    .HasConversion<string>();

                entity.Property(i => i.Status)
                    .HasConversion<string>();

                entity.HasOne(i => i.Reporter)
                    .WithMany(u => u.ReportedIncidents)
                    .HasForeignKey(i => i.ReporterId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Category)
                    .WithMany(c => c.Incidents)
                    .HasForeignKey(i => i.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Incident category configuration
            builder.Entity<IncidentCategory>(entity =>
            {
                entity.Property(c => c.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(c => c.Name).IsUnique();

                entity.HasData(
                    new IncidentCategory
                    {
                        Id = 1,
                        Name = "Phishing",
                        Description = "Phishing and social engineering incidents",
                        IsActive = true
                    },
                    new IncidentCategory
                    {
                        Id = 2,
                        Name = "Malware",
                        Description = "Malware and malicious software incidents",
                        IsActive = true
                    },
                    new IncidentCategory
                    {
                        Id = 3,
                        Name = "Unauthorised Access",
                        Description = "Unauthorised system or account access",
                        IsActive = true
                    },
                    new IncidentCategory
                    {
                        Id = 4,
                        Name = "Data Breach",
                        Description = "Exposure or loss of sensitive information",
                        IsActive = true
                    },
                    new IncidentCategory
                    {
                        Id = 5,
                        Name = "Other",
                        Description = "Other security-related incidents",
                        IsActive = true
                    }
                );
            });

            // Case assignment configuration
            builder.Entity<CaseAssignment>(entity =>
            {
                entity.HasOne(a => a.Incident)
                    .WithMany(i => i.Assignments)
                    .HasForeignKey(a => a.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Analyst)
                    .WithMany(u => u.AnalystAssignments)
                    .HasForeignKey(a => a.AnalystId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.AssignedBy)
                    .WithMany()
                    .HasForeignKey(a => a.AssignedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Case update configuration
            builder.Entity<CaseUpdate>(entity =>
            {
                entity.Property(u => u.UpdateType)
                    .HasConversion<string>();

                entity.Property(u => u.Description)
                    .IsRequired();

                entity.HasOne(u => u.Incident)
                    .WithMany(i => i.Updates)
                    .HasForeignKey(u => u.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.Author)
                    .WithMany(user => user.CaseUpdates)
                    .HasForeignKey(u => u.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Evidence configuration
            builder.Entity<Evidence>(entity =>
            {
                entity.Property(e => e.OriginalFileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.StoredFileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.ContentType)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasOne(e => e.Incident)
                    .WithMany(i => i.EvidenceItems)
                    .HasForeignKey(e => e.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.UploadedBy)
                    .WithMany(u => u.UploadedEvidence)
                    .HasForeignKey(e => e.UploadedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

