using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using baikiemtra3.Data;

namespace baikiemtra3.Controllers
{
    public class RoomType_BCS240053Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomType_BCS240053Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.RoomTypes_BCS240053.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var roomType = await _context.RoomTypes_BCS240053.FirstOrDefaultAsync(m => m.Id == id);
            if (roomType == null)
            {
                TempData["Error"] = $"Không tìm thấy loại phòng với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description")] RoomType_BCS240053 roomType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(roomType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm loại phòng thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var roomType = await _context.RoomTypes_BCS240053.FindAsync(id);
            if (roomType == null)
            {
                TempData["Error"] = $"Không tìm thấy loại phòng với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] RoomType_BCS240053 roomType)
        {
            if (id != roomType.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(roomType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật loại phòng thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var roomType = await _context.RoomTypes_BCS240053.FirstOrDefaultAsync(m => m.Id == id);
            if (roomType == null)
            {
                TempData["Error"] = $"Không tìm thấy loại phòng với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // ⚠️ KIỂM TRA ràng buộc: không cho xóa nếu còn phòng đang dùng
            bool hasRooms = await _context.Rooms_BCS240053.AnyAsync(r => r.RoomTypeId == id);
            if (hasRooms)
            {
                TempData["Error"] = "Không thể xóa loại phòng này vì đang có phòng sử dụng!";
                return RedirectToAction(nameof(Index));
            }

            var roomType = await _context.RoomTypes_BCS240053.FindAsync(id);
            if (roomType != null)
            {
                _context.RoomTypes_BCS240053.Remove(roomType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa loại phòng thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}