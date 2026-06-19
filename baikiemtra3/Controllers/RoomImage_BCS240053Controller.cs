using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using baikiemtra3.Data;

namespace baikiemtra3.Controllers
{
    public class RoomImage_BCS240053Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomImage_BCS240053Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var images = _context.RoomImages_BCS240053.Include(r => r.Room);
            return View(await images.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var img = await _context.RoomImages_BCS240053.Include(r => r.Room).FirstOrDefaultAsync(m => m.Id == id);
            if (img == null)
            {
                TempData["Error"] = $"Không tìm thấy ảnh với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(img);
        }

        public IActionResult Create()
        {
            ViewData["RoomId"] = new SelectList(_context.Rooms_BCS240053, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ImageUrl,IsThumbnail,RoomId")] RoomImage_BCS240053 img)
        {
            // Kiểm tra RoomId tồn tại
            if (!_context.Rooms_BCS240053.Any(r => r.Id == img.RoomId))
                ModelState.AddModelError("RoomId", "Phòng không tồn tại.");

            if (ModelState.IsValid)
            {
                // Nếu đánh dấu là thumbnail, bỏ thumbnail cũ của phòng đó
                if (img.IsThumbnail)
                {
                    var oldThumbs = _context.RoomImages_BCS240053
                        .Where(i => i.RoomId == img.RoomId && i.IsThumbnail);
                    foreach (var old in oldThumbs)
                        old.IsThumbnail = false;
                }

                _context.Add(img);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm ảnh thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RoomId"] = new SelectList(_context.Rooms_BCS240053, "Id", "Name", img.RoomId);
            return View(img);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var img = await _context.RoomImages_BCS240053.FindAsync(id);
            if (img == null)
            {
                TempData["Error"] = $"Không tìm thấy ảnh với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["RoomId"] = new SelectList(_context.Rooms_BCS240053, "Id", "Name", img.RoomId);
            return View(img);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ImageUrl,IsThumbnail,RoomId")] RoomImage_BCS240053 img)
        {
            if (id != img.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // ⭐ Khi chọn ảnh này làm thumbnail → tắt thumbnail cũ của phòng đó
                if (img.IsThumbnail)
                {
                    var oldThumbs = _context.RoomImages_BCS240053
                        .Where(i => i.RoomId == img.RoomId && i.IsThumbnail && i.Id != img.Id);
                    foreach (var old in oldThumbs)
                        old.IsThumbnail = false;
                }

                _context.Update(img);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật ảnh thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RoomId"] = new SelectList(_context.Rooms_BCS240053, "Id", "Name", img.RoomId);
            return View(img);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var img = await _context.RoomImages_BCS240053.Include(r => r.Room).FirstOrDefaultAsync(m => m.Id == id);
            if (img == null)
            {
                TempData["Error"] = $"Không tìm thấy ảnh với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(img);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var img = await _context.RoomImages_BCS240053.FindAsync(id);
            if (img != null)
            {
                _context.RoomImages_BCS240053.Remove(img);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa ảnh thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ⭐ Action đặc biệt: Đặt ảnh làm thumbnail từ trang Detail phòng
        [HttpPost]
        public async Task<IActionResult> SetThumbnail(int imageId, int roomId)
        {
            // Tắt tất cả thumbnail hiện tại của phòng
            var allImages = await _context.RoomImages_BCS240053
                .Where(i => i.RoomId == roomId)
                .ToListAsync();

            foreach (var img in allImages)
                img.IsThumbnail = (img.Id == imageId);

            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật ảnh đại diện!";
            return RedirectToAction("Details", "Room_BCS240053", new { id = roomId });
        }
    }
}