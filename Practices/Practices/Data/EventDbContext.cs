using Microsoft.EntityFrameworkCore;
using Practices.Models;

namespace Practices.Data
{
    public class EventDbContext:DbContext
    {
        public DbSet<Event> Events { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Junction> Junctions { get; set; }
        public EventDbContext(DbContextOptions<EventDbContext> options):base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Participant>()
                .HasIndex(p=>p.Email)
                .IsUnique();
            modelBuilder.Entity<Junction>()
                .HasKey(j => new {j.ParticipantId, j.SessionId });
            modelBuilder.Entity<Junction>()
                .HasOne(p=> p.Participants)
                .WithMany(j=>j.Junctions)
                .HasForeignKey(p=>p.ParticipantId);
            modelBuilder.Entity<Junction>()
                .HasOne(s=> s.Sessions)
                .WithMany(j=>j.Junctions)
                .HasForeignKey(s=>s.SessionId);

            modelBuilder.Entity<Event>()
                .HasData(
                    new Event
                    {
                        EventId = 1,
                        Title = "Tech Conference 2023",
                        Description = "A conference about the latest in technology.",
                        Date = new DateTime(2023, 11, 15),
                        Location = "New York"
                    },
                    new Event
                    {
                        EventId = 2,
                        Title = "Health & Wellness Expo",
                        Description = "An expo focused on health and wellness products and services.",
                        Date = new DateTime(2023, 12, 5),
                        Location = "Los Angeles"
                    }
                );
            modelBuilder.Entity<Session>()
                .HasData(
                    new Session
                    {
                        SessionId = 1,
                        Title = "The Future of AI",
                        Speaker = "Dr. Jane Smith",
                        StartTime = new DateTime(2023, 11, 15, 10, 0, 0),
                        EndTime = new DateTime(2023, 11, 15, 11, 0, 0),
                        EventId = 1
                    },
                    new Session
                    {
                        SessionId = 2,
                        Title = "Cybersecurity Trends",
                        Speaker = "John Doe",
                        StartTime = new DateTime(2023, 11, 15, 11, 30, 0),
                        EndTime = new DateTime(2023, 11, 15, 12, 30, 0),
                        EventId = 1
                    },
                    new Session
                    {
                        SessionId = 3,
                        Title = "Nutrition for a Healthy Life",
                        Speaker = "Dr. Emily White",
                        StartTime = new DateTime(2023, 12, 5, 10, 0, 0),
                        EndTime = new DateTime(2023, 12, 5, 11, 0, 0),
                        EventId = 2
                    },
                    new Session
                    {
                        SessionId = 4,
                        Title = "Mental Health Awareness",
                        Speaker = "Dr. Michael Brown",
                        StartTime = new DateTime(2023, 12, 5, 11, 30, 0),
                        EndTime = new DateTime(2023, 12, 5, 12, 30, 0),
                        EventId = 2
                    }
                );
            modelBuilder.Entity<Participant>()
                .HasData(
                    new Participant
                    {
                        ParticipantId = 1,
                        Name = "Alice Johnson",
                        Email = "alice@gmail.com",
                        Phone = "123-456-7890"
                    },
                    new Participant
                    {
                        ParticipantId = 2,
                        Name = "Bob Smith",
                        Email = "bob@gmail.com",
                        Phone = "987-654-3210"
                    });
                    }
    }
}
