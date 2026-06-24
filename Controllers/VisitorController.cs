using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class VisitorController : Controller
    {
        private readonly IVisitorService _visitorService;
        private readonly IStudentService _studentService;

        public VisitorController(IVisitorService visitorService, IStudentService studentService)
        {
            _visitorService = visitorService;
            _studentService = studentService;
        }

        // GET: Visitor
        public async Task<IActionResult> Index()
        {
            var visitors = await _visitorService.GetAllAsync();
            return View(visitors);
        }

        // POST: Visitor/Add
        [HttpPost]
        public async Task<IActionResult> Add(Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                await _visitorService.AddAsync(visitor);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllAsync();
            return View(visitor);
        }

        // POST: Visitor/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Visitor visitor)
        {
            if (id != visitor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _visitorService.UpdateAsync(visitor);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllAsync();
            return View(visitor);
        }

        // POST: Visitor/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _visitorService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
