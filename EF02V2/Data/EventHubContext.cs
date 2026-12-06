using EF02V2.Configurations;
using EF02V2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace EF02V2.Data
{
    public class EventHubContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }

        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }

        public DbSet<Event> Events { get; set; }

        public DbSet<Attendee> Attendees { get; set; }

        public DbSet<Badge> Badges { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // OrganizerProfile One To One
            modelBuilder.Entity<OrganizerProfile>(builder =>
            {
                builder.HasKey(p => p.Id);

                builder.HasOne(p => p.Organizer)
                       .WithOne(o => o.Profile)
                       .HasForeignKey<OrganizerProfile>(
                           p => p.OrganizerId);
            });

            // Badge One To One
            modelBuilder.Entity<Badge>(builder =>
            {
                builder.HasKey(b => b.Id);

                builder.Property(b => b.Tier)
                       .IsRequired();

                builder.HasIndex(b => b.BadgeNumber)
                       .IsUnique();

                builder.HasIndex(b => b.AttendeeId)
                       .IsUnique();

                builder.HasOne(b => b.Attendee)
                       .WithOne(a => a.Badge)
                       .HasForeignKey<Badge>(
                           b => b.AttendeeId);
            });

            // Event Configuration
            modelBuilder.ApplyConfiguration(
                new EventConfiguration());
        }
    }
}
