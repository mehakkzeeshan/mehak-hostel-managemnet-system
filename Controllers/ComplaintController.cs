using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class ComplaintController : Controller
    {
        private readonly IComplaintService _complaintService;
        private readonly IStudentService _studentService;

        public ComplaintController(IComplaintService complaintService, IStudentService studentService)
        {
            _complaintService = complaintService;
            _studentService = studentService;
        }

        // GET: Complaint
        public async Task<IActionResult> Index()
        {
            var complaints = await _complaintService.GetAllAsync();
            return View(complaints);
        }

        // POST: Complaint/Add
        [HttpPost]
        public async Task<IActionResult> Add(Complaint complaint)
        {
            if (ModelState.IsValid)
            {
                await _complaintService.AddAsync(complaint);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllAsync();
            return View(complaint);
        }

        // POST: Complaint/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Complaint complaint)
        {
            if (id != complaint.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _complaintService.UpdateAsync(complaint);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllAsync();
            return View(complaint);
        }

        // POST: Complaint/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _complaintService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
