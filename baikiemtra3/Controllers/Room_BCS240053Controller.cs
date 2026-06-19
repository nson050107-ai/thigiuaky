using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using baikiemtra3.Data;

namespace baikiemtra3.Controllers
{
    public class Room_BCS240053Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Room_BCS240053Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Index – tìm kiếm, lọc, sắp xếp
        public async Task<IActionResult> Index(
            string? searchString,
            int? roomTypeId,
            bool? isAvailable,
            decimal? maxPrice,
            string? sortOrder)
        {
            // Giữ lại điều kiện tìm kiếm trên View
            ViewData["CurrentSearch"] = searchString;
            ViewData["CurrentRoomType"] = roomTypeId;
            ViewData["CurrentAvailable"] = isAvailable;
            ViewData["CurrentMaxPrice"] = maxPrice;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["RoomTypeId"] = new SelectList(_context.RoomTypes_BCS240053, "Id", "Name", roomTypeId);

            var rooms = _context.Rooms_BCS240053
                .Include(r => r.RoomType)
                .AsQueryable();

            // Tìm kiếm theo tên
            if (!string.IsNullOrEmpty(searchString))
                rooms = rooms.Where(r => r.Name.Contains(searchString));

            // Lọc theo loại phòng
            if (roomTypeId.HasValue)
                rooms = rooms.Where(r => r.RoomTypeId == roomTypeId);

            // Lọc theo trạng thái còn phòng
            if (isAvailable.HasValue)
                rooms = rooms.Where(r => r.IsAvailable == isAvailable);

            // Lọc theo giá tối đa
            if (maxPrice.HasValue)
                rooms = rooms.Where(r => r.Price <= maxPrice);

            // Sắp xếp
            rooms = sortOrder switch
            {
                "price_asc" => rooms.OrderBy(r => r.Price),
                "price_desc" => rooms.OrderByDescending(r => r.Price),
                "area_desc" => rooms.OrderByDescending(r => r.Area),
                _ => rooms.OrderBy(r => r.Id)
            };

            var result = await rooms.ToListAsync();

            // Thông báo khi không có kết quả
            if (!result.Any() && (searchString != null || roomTypeId != null || isAvailable != null || maxPrice != null))
                ViewBag.NoResult = "Không tìm thấy phòng nào phù hợp với điều kiện tìm kiếm.";

            return View(result);
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var room = await _context.Rooms_BCS240053
                .Include(r => r.RoomType)
                .Include(r => r.RoomImages)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (room == null)
            {
                TempData["Error"] = $"Không tìm thấy phòng với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            if (room.RoomImages == null || !room.RoomImages.Any())
                ViewBag.NoImage = "Phòng này chưa có ảnh.";

            return View(room);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewData["RoomTypeId"] = new SelectList(_context.RoomTypes_BCS240053, "Id", "Name");
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Name,Price,Area,IsAvailable,Description,RoomTypeId")] Room_BCS240053 room)
        {
            // Kiểm tra RoomTypeId tồn tại
            if (!_context.RoomTypes_BCS240053.Any(rt => rt.Id == room.RoomTypeId))
                ModelState.AddModelError("RoomTypeId", "Loại phòng không tồn tại.");

            // Kiểm tra tên phòng trùng trong cùng loại
            if (_context.Rooms_BCS240053.Any(r => r.Name == room.Name && r.RoomTypeId == room.RoomTypeId))
                ModelState.AddModelError("Name", "Tên phòng đã tồn tại trong loại phòng này.");

            if (ModelState.IsValid)
            {
                _context.Add(room);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm phòng thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RoomTypeId"] = new SelectList(_context.RoomTypes_BCS240053, "Id", "Name", room.RoomTypeId);
            return View(room);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var room = await _context.Rooms_BCS240053.FindAsync(id);
            if (room == null)
            {
                TempData["Error"] = $"Không tìm thấy phòng với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RoomTypeId"] = new SelectList(_context.RoomTypes_BCS240053, "Id", "Name", room.RoomTypeId);
            return View(room);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Name,Price,Area,IsAvailable,Description,RoomTypeId")] Room_BCS240053 room)
        {
            if (id != room.Id) return NotFound();

            // Kiểm tra RoomTypeId tồn tại
            if (!_context.RoomTypes_BCS240053.Any(rt => rt.Id == room.RoomTypeId))
                ModelState.AddModelError("RoomTypeId", "Loại phòng không tồn tại.");

            // Kiểm tra tên phòng trùng (loại trừ chính nó)
            if (_context.Rooms_BCS240053.Any(r => r.Name == room.Name && r.RoomTypeId == room.RoomTypeId && r.Id != room.Id))
                ModelState.AddModelError("Name", "Tên phòng đã tồn tại trong loại phòng này.");

            if (ModelState.IsValid)
            {
                _context.Update(room);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật phòng thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RoomTypeId"] = new SelectList(_context.RoomTypes_BCS240053, "Id", "Name", room.RoomTypeId);
            return View(room);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var room = await _context.Rooms_BCS240053
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (room == null)
            {
                TempData["Error"] = $"Không tìm thấy phòng với Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            return View(room);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms_BCS240053.FindAsync(id);
            if (room != null)
            {
                _context.Rooms_BCS240053.Remove(room);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa phòng thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}