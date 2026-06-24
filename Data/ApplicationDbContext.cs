using System;
using Microsoft.EntityFrameworkCore;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Fee> Fees { get; set; } = null!;
        public DbSet<Complaint> Complaints { get; set; } = null!;
        public DbSet<Visitor> Visitors { get; set; } = null!;
        public DbSet<Notice> Notices { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Relationships

            // Room -> Students (1-to-many)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Room)
                .WithMany(r => r.Students)
                .HasForeignKey(s => s.RoomId)
                .OnDelete(DeleteBehavior.SetNull);

            // Student -> Fees (1-to-many)
            modelBuilder.Entity<Fee>()
                .HasOne(f => f.Student)
                .WithMany(s => s.Fees)
                .HasForeignKey(f => f.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student -> Complaints (1-to-many)
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Student)
                .WithMany(s => s.Complaints)
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student -> Visitors (1-to-many)
            modelBuilder.Entity<Visitor>()
                .HasOne(v => v.Student)
                .WithMany(s => s.Visitors)
                .HasForeignKey(v => v.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Data

            // 1. Rooms
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, RoomNo = "101-A", Block = "Block Alpha", Status = "Full", MaxOccupancy = 2, CurrentOccupancy = 2 },
                new Room { Id = 2, RoomNo = "205-B", Block = "Block Beta", Status = "Available", MaxOccupancy = 2, CurrentOccupancy = 1 }
            );

            // 2. Students
            modelBuilder.Entity<Student>().HasData(
                new Student 
                { 
                    Id = 1, 
                    FullName = "John Doe", 
                    Email = "john@example.com", 
                    Phone = "123-456-7890", 
                    Department = "Engineering", 
                    RoomId = 1, 
                    RoomNo = "101-A", 
                    JoinDate = new DateTime(2024, 5, 15, 0, 0, 0, DateTimeKind.Utc), 
                    Status = "Active" 
                },
                new Student 
                { 
                    Id = 2, 
                    FullName = "Sarah Smith", 
                    Email = "sarah@example.com", 
                    Phone = "987-654-3210", 
                    Department = "Business", 
                    RoomId = 2, 
                    RoomNo = "205-B", 
                    JoinDate = new DateTime(2024, 5, 14, 0, 0, 0, DateTimeKind.Utc), 
                    Status = "Pending" 
                },
                new Student 
                { 
                    Id = 3, 
                    FullName = "Mark Z.", 
                    Email = "mark@example.com", 
                    Phone = "555-019-2834", 
                    Department = "Engineering", 
                    RoomId = 1, 
                    RoomNo = "101-A", 
                    JoinDate = new DateTime(2024, 1, 12, 0, 0, 0, DateTimeKind.Utc), 
                    Status = "Active" 
                }
            );

            // 3. Fees
            modelBuilder.Entity<Fee>().HasData(
                new Fee { Id = 1, StudentId = 1, Amount = 500.00m, DueDate = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), Status = "Pending" },
                new Fee { Id = 2, StudentId = 2, Amount = 600.00m, DueDate = new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc), PaidDate = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc), Status = "Paid" },
                new Fee { Id = 3, StudentId = 3, Amount = 500.00m, DueDate = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), Status = "Overdue" }
            );

            // 4. Complaints
            modelBuilder.Entity<Complaint>().HasData(
                new Complaint { Id = 1, StudentId = 1, Title = "WiFi issue", Description = "Internet connection is very slow in Room 101-A.", DateFiled = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), Status = "Pending" },
                new Complaint { Id = 2, StudentId = 3, Title = "AC not cooling", Description = "Air conditioner in Block A room 101 is not cooling properly.", DateFiled = new DateTime(2026, 6, 16, 0, 0, 0, DateTimeKind.Utc), Status = "Resolved" }
            );

            // 5. Visitors
            modelBuilder.Entity<Visitor>().HasData(
                new Visitor { Id = 1, StudentId = 1, Name = "David Doe", Relation = "Father", Purpose = "Monthly visit", VisitDate = new DateTime(2026, 6, 20, 0, 0, 0, DateTimeKind.Utc), ContactNumber = "111-222-3333" }
            );

            // 6. Notices
            modelBuilder.Entity<Notice>().HasData(
                new Notice { Id = 1, Title = "Hostel Fees Due", Content = "Please clear all pending fees before the end of the month to avoid fine.", PublishedDate = new DateTime(2026, 6, 11, 0, 0, 0, DateTimeKind.Utc), IsActive = true },
                new Notice { Id = 2, Title = "Maintenance Notice", Content = "Block Alpha elevator will be under maintenance on Sunday from 9 AM to 12 PM.", PublishedDate = new DateTime(2026, 6, 20, 0, 0, 0, DateTimeKind.Utc), IsActive = true }
            );

            // 7. Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin@hostel.com", PasswordHash = "admin123", Role = "Admin" }
            );
        }
    }
}
