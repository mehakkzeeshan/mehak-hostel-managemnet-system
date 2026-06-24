using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class NoticeController : Controller
    {
        private readonly INoticeService _noticeService;

        public NoticeController(INoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        // GET: Notice
        public async Task<IActionResult> Index()
        {
            var notices = await _noticeService.GetAllAsync();
            return View(notices);
        }

        // POST: Notice/Add
        [HttpPost]
        public async Task<IActionResult> Add(Notice notice)
        {
            if (ModelState.IsValid)
            {
                await _noticeService.AddAsync(notice);
                return RedirectToAction(nameof(Index));
            }
            return View(notice);
        }

        // POST: Notice/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Notice notice)
        {
            if (id != notice.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _noticeService.UpdateAsync(notice);
                return RedirectToAction(nameof(Index));
            }
            return View(notice);
        }

        // POST: Notice/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _noticeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
