using System;

namespace HostelManagementFrontend.Models
{
    public class Complaint
    {
        public int Id { get; set; }
        
        // Foreign Key to Student
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DateFiled { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // "Pending", "Resolved", "In Progress"
    }
}
