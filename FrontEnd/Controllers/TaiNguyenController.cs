using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Controllers
{
    public class TaiNguyenController : Controller
    {
        private readonly ITaiNguyenService _taiNguyenService;
        private readonly IAuthService _authService;
        private readonly ILogger<TaiNguyenController> _logger;

        public TaiNguyenController(ITaiNguyenService taiNguyenService, IAuthService authService, ILogger<TaiNguyenController> logger)
        {
            _taiNguyenService = taiNguyenService;
            _authService = authService;
            _logger = logger;
        }

        // GET: TaiNguyen/Index
        public async Task<IActionResult> Index(string? searchTerm, int? loaiTaiNguyenId, string? viTri, int page = 1)
        {
            _logger.LogInformation("[TaiNguyenController] GET Index, searchTerm={SearchTerm}, loaiTaiNguyenId={LoaiTaiNguyenId}, viTri={ViTri}, page={Page}", searchTerm, loaiTaiNguyenId, viTri, page);
            var searchModel = new TaiNguyenSearchModel
            {
                SearchTerm = searchTerm,
                LoaiTaiNguyenId = loaiTaiNguyenId,
                ViTri = viTri,
                Page = page,
                PageSize = 12
            };

            var result = await _taiNguyenService.TimKiemTaiNguyenAsync(searchModel);
            ViewBag.LoaiTaiNguyen = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
            ViewBag.SearchModel = searchModel;

            return View(result);
        }

        // GET: TaiNguyen/ChiTiet/5
        public async Task<IActionResult> ChiTiet(int id)
        {
            _logger.LogInformation("[TaiNguyenController] GET ChiTiet (id={Id})", id);
            
            if (id <= 0)
            {
                return NotFound("Không tìm thấy tài nguyên hoặc id không hợp lệ.");
            }
            
            try
            {
                // Lấy thông tin chi tiết tài nguyên
                var taiNguyen = await _taiNguyenService.LayTaiNguyenChiTietAsync(id);
                if (taiNguyen == null)
                {
                    return NotFound("Không tìm thấy tài nguyên.");
                }

                // Lấy lịch sử đặt chỗ gần đây (30 ngày gần nhất)
                var tuNgay = DateTime.Now.AddDays(-30);
                var lichSuDatCho = await _taiNguyenService.LayLichSuDatChoAsync(id, tuNgay, DateTime.Now);
                taiNguyen.LichSuDatCho = lichSuDatCho;

                // Lấy thống kê
                var thongKe = await _taiNguyenService.LayThongKeTaiNguyenAsync(id);
                ViewBag.LuotDatHomNay = thongKe.GetValueOrDefault("luotDatHomNay", 0);
                ViewBag.LuotDatTuanNay = thongKe.GetValueOrDefault("luotDatTuanNay", 0);
                ViewBag.TyLeSuDung = thongKe.GetValueOrDefault("tyLeSuDung", "0%");
                ViewBag.TongLuotDat = thongKe.GetValueOrDefault("tongLuotDat", 0);

                // Lấy lịch đặt của tài nguyên này
                var lichDat = await _taiNguyenService.LayLichDatCuaTaiNguyenAsync(id);
                ViewBag.LichDat = lichDat;

                return View(taiNguyen);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenController] Lỗi khi lấy chi tiết tài nguyên: {Message}", ex.Message);
                TempData["Error"] = "Có lỗi xảy ra khi tải thông tin tài nguyên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: TaiNguyen/Admin (chỉ Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            var taiNguyen = await _taiNguyenService.LayTatCaTaiNguyenAsync();
            return View(taiNguyen);
        }

        // GET: TaiNguyen/Them (chỉ Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Them()
        {
            ViewBag.LoaiTaiNguyen = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
            return View(new TaiNguyenCreateModel());
        }

        // POST: TaiNguyen/Them
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(TaiNguyenCreateModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _taiNguyenService.ThemTaiNguyenAsync(model);
                if (result)
                {
                    TempData["Success"] = "Thêm tài nguyên thành công!";
                    return RedirectToAction(nameof(Admin));
                }
                ModelState.AddModelError("", "Có lỗi xảy ra khi thêm tài nguyên.");
            }

            ViewBag.LoaiTaiNguyen = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
            return View(model);
        }

        // GET: TaiNguyen/Sua/5 (chỉ Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Sua(int id)
        {
            if (id <= 0)
            {
                return NotFound("Không tìm thấy tài nguyên hoặc id không hợp lệ.");
            }
            var taiNguyen = await _taiNguyenService.LayTaiNguyenTheoIdAsync(id);
            if (taiNguyen == null)
            {
                return NotFound();
            }

            ViewBag.LoaiTaiNguyen = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
            return View(taiNguyen);
        }

        // POST: TaiNguyen/Sua/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, TaiNguyenUpdateModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _taiNguyenService.CapNhatTaiNguyenAsync(id, model);
                if (result)
                {
                    TempData["Success"] = "Cập nhật tài nguyên thành công!";
                    return RedirectToAction(nameof(Admin));
                }
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật tài nguyên.");
            }

            ViewBag.LoaiTaiNguyen = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
            return View(model);
        }

        // POST: TaiNguyen/Xoa/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var result = await _taiNguyenService.XoaTaiNguyenAsync(id);
            if (result)
            {
                TempData["Success"] = "Xóa tài nguyên thành công!";
            }
            else
            {
                TempData["Error"] = "Có lỗi xảy ra khi xóa tài nguyên.";
            }
            return RedirectToAction(nameof(Admin));
        }
    }
} 