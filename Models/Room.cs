using System.Collections.Generic;

namespace HostelManagementFrontend.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNo { get; set; } = string.Empty;
        public string Block { get; set; } = string.Empty;
        public string Status { get; set; } = "Available"; // "Available", "Full", "Maintenance"
        public int MaxOccupancy { get; set; } = 2;
        public int CurrentOccupancy { get; set; } = 0;

        // Navigation property
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
