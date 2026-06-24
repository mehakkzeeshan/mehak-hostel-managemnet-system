using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class FeeController : Controller
    {
        private readonly IFeeService _feeService;
        private readonly IStudentService _studentService;

        public FeeController(IFeeService feeService, IStudentService studentService)
        {
            _feeService = feeService;
            _studentService = studentService;
        }

        // GET: Fee
        public async Task<IActionResult> Index()
        {
            var fees = await _feeService.GetAllAsync();
            return View(fees);
        }

        // POST: Fee/Add
        [HttpPost]
        public async Task<IActionResult> Add(Fee fee)
        {
            if (ModelState.IsValid)
            {
                await _feeService.AddAsync(fee);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllAsync();
            return View(fee);
        }

        // POST: Fee/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Fee fee)
        {
            if (id != fee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _feeService.UpdateAsync(fee);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllAsync();
            return View(fee);
        }

        // POST: Fee/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _feeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
