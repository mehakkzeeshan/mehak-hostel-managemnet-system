using System;

namespace HostelManagementFrontend.Models
{
    public class Fee
    {
        public int Id { get; set; }
        
        // Foreign Key to Student
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public string Status { get; set; } = "Pending"; // "Pending", "Paid", "Overdue"
    }
}
