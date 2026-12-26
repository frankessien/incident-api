using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using incident_api.Models;
using Microsoft.EntityFrameworkCore;

namespace incident_api.Data
{
    public class IncidentResponsContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source = incidentResponse.db")
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
        }

        public DbSet<Incident> Incidents => Set<Incident>();
        public DbSet<Technician> Technicians => Set<Technician>();
        public DbSet<IncidentComment> IncidentComments => Set<IncidentComment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Technician>(t =>
            {
                t.HasMany(t=> t.AssignedIncidents)
                .WithOne(i => i.Technician)
                .HasForeignKey(i => i.TechnicianId)
                .OnDelete(DeleteBehavior.Cascade);

                t.HasQueryFilter(t => !t.IsActive);
                t.HasData(

                    new Technician
                    {
                        Id = 1,
                        FullName = "james",
                        Email = "james@email.com",
                        IsActive = true

                    },
                    new Technician
                    {
                        Id = 2,
                        FullName = "Frank",
                        Email = "Frank@email.com",
                        IsActive = true

                    },
                    new Technician
                    {
                        Id = 3,
                        FullName = "Mike",
                        Email = "Mike@email.com",
                        IsActive = false

                    }
            );

            });

            modelBuilder.Entity<Incident>(i => 
            {
                i.HasOne(i =>i.Comment)
                .WithOne(c => c.Incident)
                .HasForeignKey<IncidentComment>(c => c.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);

                i.HasData(
                    new Incident
                    {   Id = 1,
                        ReferenceCode = "INC-001",
                        Title = "Printer offline on 3rd floor",
                        Description = "HP LaserJet 400 not responding to print jobs since 9 AM.",
                        Priority = IncidentPriority.Low,
                        Status = IncidentStatus.Open,
                        ReportedBy = "j.smith",
                        CreatedAt = new DateTime(2026, 12, 23, 9, 15, 0)
                    },
                    new Incident
                    {   Id = 2,
                        ReferenceCode = "INC-002",
                        Title = "Email server down",
                        Description = "Exchange server not sending outbound mail. Affects all departments.",
                        Priority = IncidentPriority.Critical,
                        Status = IncidentStatus.InProgress,
                        ReportedBy = "m.chen",
                        TechnicianId = 2,
                        CreatedAt = new DateTime(2026, 12, 24, 14, 30, 0)
                    },
                    new Incident
                    {   
                        Id = 3,
                        ReferenceCode = "INC-003",
                        Title = "Slow internet in meeting room B",
                        Description = "Speeds dropping below 5 Mbps during video calls.",
                        Priority = IncidentPriority.Medium,
                        Status = IncidentStatus.Resolved,
                        ReportedBy = "a.okafor",
                        TechnicianId = 1,
                        CreatedAt = new DateTime(2026, 12, 20, 11, 0, 0),
                        ResolvedAt = new DateTime(2026, 12, 20, 16, 45, 0)
                    },
                    new Incident
                    {   Id = 4,
                        ReferenceCode = "INC-004",
                        Title = "Laptop won't boot after update",
                        Description = "Windows Update stuck at 87%, machine stuck in reboot loop.",
                        Priority = IncidentPriority.High,
                        Status = IncidentStatus.InProgress,
                        ReportedBy = "r.patel",
                        TechnicianId = 1,
                        CreatedAt = new DateTime(2026, 12, 25, 8, 10, 0)
                    },
                    new Incident
                    {   Id = 5,
                        ReferenceCode = "INC-005",
                        Title = "Backup job failed",
                        Description = "Nightly SQL backup to NAS failed with disk full error.",
                        Priority = IncidentPriority.High,
                        Status = IncidentStatus.Open,
                        ReportedBy = "system",
                        CreatedAt = new DateTime(2026, 12, 25, 2, 0, 0)
                    }
                );

            });

            modelBuilder.Entity<IncidentComment>(c =>
            {
                c.HasData(
                    new IncidentComment
                    {
                        Id = 1,
                        IncidentId = 1,
                        Message = "Server restored to full capacity after failover to backup cluster. Root cause: disk failure on node-3.",
                        CreatedAt = new DateTime(2026, 12, 26, 14, 30, 0),
                        Author = "John Smith"
                    }
                );
            });
        }
    }
}