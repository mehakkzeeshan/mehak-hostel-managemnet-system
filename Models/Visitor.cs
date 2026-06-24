using System;

namespace HostelManagementFrontend.Models
{
    public class Visitor
    {
        public int Id { get; set; }
        
        // Foreign Key to Student
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public DateTime VisitDate { get; set; } = DateTime.Now;
        public string ContactNumber { get; set; } = string.Empty;
    }
}
