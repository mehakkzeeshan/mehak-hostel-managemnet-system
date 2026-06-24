using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IRoomService _roomService;
        private readonly IFeeService _feeService;
        private readonly IComplaintService _complaintService;

        public DashboardController(
            IStudentService studentService,
            IRoomService roomService,
            IFeeService feeService,
            IComplaintService complaintService)
        {
            _studentService = studentService;
            _roomService = roomService;
            _feeService = feeService;
            _complaintService = complaintService;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetAllAsync();
            var rooms = await _roomService.GetAllAsync();
            var fees = await _feeService.GetAllAsync();
            var complaints = await _complaintService.GetAllAsync();

            ViewBag.TotalStudents = students.Count();
            ViewBag.AvailableRooms = rooms.Count(r => r.CurrentOccupancy < r.MaxOccupancy);
            ViewBag.PendingFeesCount = fees.Count(f => f.Status == "Pending" || f.Status == "Overdue");
            ViewBag.ComplaintsCount = complaints.Count(c => c.Status == "Pending");
            ViewBag.RecentStudents = students.OrderByDescending(s => s.JoinDate).Take(5).ToList();

            return View(students.ToList());
        }
    }
}
