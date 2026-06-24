using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: Room
        public async Task<IActionResult> Index()
        {
            var rooms = await _roomService.GetAllAsync();
            return View(rooms);
        }

        // GET: Room/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }
            return View(room);
        }

        // POST: Room/Add
        [HttpPost]
        public async Task<IActionResult> Add(Room room)
        {
            if (ModelState.IsValid)
            {
                await _roomService.AddAsync(room);
                return RedirectToAction(nameof(Index));
            }
            return View(room);
        }

        // POST: Room/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _roomService.UpdateAsync(room);
                return RedirectToAction(nameof(Index));
            }
            return View(room);
        }

        // POST: Room/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _roomService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}