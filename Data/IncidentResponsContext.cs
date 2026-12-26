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

            });

            modelBuilder.Entity<Incident>(i => 
            {
                i.HasOne(i =>i.Comment)
                .WithOne(c => c.Incident)
                .HasForeignKey<IncidentComment>(c => c.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);

            });
        }
    }
}