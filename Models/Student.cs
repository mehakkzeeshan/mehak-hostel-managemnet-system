using System;
using System.Collections.Generic;

namespace HostelManagementFrontend.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        
        // Foreign Key to Room
        public int? RoomId { get; set; }
        public Room? Room { get; set; }

        public string RoomNo { get; set; } = string.Empty; // Helper property matching static UI views
        public DateTime JoinDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Active"; // "Active", "Pending", "Inactive"

        // Navigation properties
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
        public ICollection<Visitor> Visitors { get; set; } = new List<Visitor>();
    }
}
