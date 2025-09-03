using System;
using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Controllers
{
    [Authorize]
    public class DatChoController : Controller
    {
        private readonly IDatChoService _datChoService;
        private readonly ITaiNguyenService _taiNguyenService;
        private readonly IAuthService _authService;
        private readonly ILogger<DatChoController> _logger;

        public DatChoController(IDatChoService datChoService, ITaiNguyenService taiNguyenService, IAuthService authService, ILogger<DatChoController> logger)
        {
            _datChoService = datChoService;
            _taiNguyenService = taiNguyenService;
            _authService = authService;
            _logger = logger;
        }

        // GET: DatCho/Index
        public async Task<IActionResult> Index(int page = 1)
        {
            _logger.LogInformation("[DatChoController] GET Index, page={Page}", page);
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var datCho = await _datChoService.LayDanhSachDatChoAsync();
            ViewBag.DanhSachTaiNguyen = await _taiNguyenService.LayTatCaTaiNguyenAsync();
            return View(datCho);
        }

        // GET: DatCho/LichSu
        public async Task<IActionResult> LichSu(int page = 1)
        {
            Console.WriteLine($"[DatChoController] GET LichSu, page={page}");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var lichSu = await _datChoService.LayLichSuDatChoAsync();
            return View(lichSu);
        }

        // GET: DatCho/ChiTiet/5
        public async Task<IActionResult> ChiTiet(int id)
        {
            Console.WriteLine($"[DatChoController] GET ChiTiet, id={id}");
            var datCho = await _datChoService.LayDatChoTheoIdAsync(id);
            if (datCho == null)
            {
                Console.WriteLine("[DatChoController] Không tìm thấy đặt chỗ");
                return NotFound();
            }

            // Kiểm tra quyền xem
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            if (datCho.NguoiDungId != nguoiDung.NguoiDungId && nguoiDung.VaiTro != "Admin")
            {
                Console.WriteLine("[DatChoController] Không có quyền xem chi tiết đặt chỗ này");
                return Forbid();
            }

            return View(datCho);
        }

        // GET: DatCho/DatCho/5
        public async Task<IActionResult> DatCho(int taiNguyenId)
        {
            Console.WriteLine($"[DatChoController] GET DatCho, taiNguyenId={taiNguyenId}");
            var taiNguyen = await _taiNguyenService.LayTaiNguyenTheoIdAsync(taiNguyenId);
            if (taiNguyen == null)
            {
                Console.WriteLine("[DatChoController] Không tìm thấy tài nguyên");
                return NotFound();
            }

            ViewBag.TaiNguyen = taiNguyen;
            return View(new DatChoCreateModel { TaiNguyenId = taiNguyenId });
        }

        // POST: DatCho/DatCho
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatCho(DatChoCreateModel model)
        {
            Console.WriteLine($"[DatChoController] POST DatCho, TaiNguyenId={model.TaiNguyenId}");
            if (ModelState.IsValid)
            {
                var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
                if (nguoiDung == null)
                {
                    return RedirectToAction("Login", "Auth");
                }
                // Đảm bảo NguoiDungId là int, nếu model.NguoiDungId là int thì giữ nguyên, nếu là string thì sửa lại
                model.NguoiDungId = nguoiDung.NguoiDungId;

                var result = await _datChoService.TaoDatChoAsync(model);
                Console.WriteLine($"[DatChoController] Kết quả đặt chỗ: {(result ? "Thành công" : "Thất bại")}");
                if (result)
                {
                    TempData["Success"] = "Đặt chỗ thành công! Vui lòng chờ phê duyệt.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Có lỗi xảy ra khi đặt chỗ. Vui lòng thử lại.");
            }
            else
            {
                Console.WriteLine("[DatChoController] ModelState không hợp lệ khi đặt chỗ");
            }

            var taiNguyen = await _taiNguyenService.LayTaiNguyenTheoIdAsync(model.TaiNguyenId);
            ViewBag.TaiNguyen = taiNguyen;
            return View(model);
        }

        // POST: DatCho/TaoDatCho (từ form Index)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDatCho(int taiNguyenId, DateTime ngaySuDung, string thoiGianBatDau, string thoiGianKetThuc, string mucDichSuDung, string? ghiChu)
        {
            _logger.LogInformation("[DatChoController] POST TaoDatCho, TaiNguyenId={TaiNguyenId}", taiNguyenId);
            
            try
            {
                var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
                if (nguoiDung == null)
                {
                    return RedirectToAction("Login", "Auth");
                }

                // Tạo model từ form data
                var model = new DatChoCreateModel
                {
                    TaiNguyenId = taiNguyenId,
                    ThoiGianBatDau = ngaySuDung.Date.Add(TimeSpan.Parse(thoiGianBatDau)),
                    ThoiGianKetThuc = ngaySuDung.Date.Add(TimeSpan.Parse(thoiGianKetThuc)),
                    MucDichSuDung = mucDichSuDung,
                    GhiChu = ghiChu,
                    NguoiDungId = nguoiDung.NguoiDungId
                };

                var result = await _datChoService.TaoDatChoAsync(model);
                _logger.LogInformation("[DatChoController] Kết quả đặt chỗ: {Result}", result ? "Thành công" : "Thất bại");
                
                if (result)
                {
                    TempData["Success"] = "Đặt chỗ thành công! Vui lòng chờ phê duyệt.";
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi đặt chỗ. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoController] Lỗi khi tạo đặt chỗ");
                TempData["Error"] = "Có lỗi xảy ra khi đặt chỗ. Vui lòng thử lại.";
            }
            
            return RedirectToAction(nameof(Index));
        }

        // POST: DatCho/HuyDatCho/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDatCho(int id)
        {
            Console.WriteLine($"[DatChoController] POST HuyDatCho, id={id}");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var result = await _datChoService.HuyDatChoAsync(id);
            
            Console.WriteLine($"[DatChoController] Kết quả hủy đặt chỗ: {(result ? "Thành công" : "Thất bại")}");
            
            if (result)
            {
                TempData["Success"] = "Hủy đặt chỗ thành công!";
            }
            else
            {
                TempData["Error"] = "Có lỗi xảy ra khi hủy đặt chỗ.";
            }
            
            return RedirectToAction(nameof(Index));
        }

        // GET: DatCho/Admin (chỉ Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin(int page = 1, string? trangThai = null)
        {
            _logger.LogInformation("[DatChoController] GET Admin, page={Page}, trangThai={TrangThai}", page, trangThai);
            var datCho = await _datChoService.LayTatCaDatChoAsync(page, trangThai);
            
            // Debug logging
            _logger.LogInformation("[DatChoController] Số lượng đặt chỗ nhận được: {Count}", datCho?.Count ?? 0);
            if (datCho != null && datCho.Any())
            {
                _logger.LogInformation("[DatChoController] Đặt chỗ đầu tiên: ID={Id}, TrangThai={TrangThai}, NguoiDat={NguoiDat}", 
                    datCho.First().LichTaiNguyenId, datCho.First().TrangThaiDatCho, datCho.First().HoTenNguoiDat);
            }
            
            ViewBag.DatChoList = datCho;
            ViewBag.TrangThai = trangThai;
            
            // Tính toán thống kê
            ViewBag.ChoDuyet = datCho?.Count(x => x.TrangThaiDatCho == "Pending") ?? 0;
            ViewBag.DaDuyet = datCho?.Count(x => x.TrangThaiDatCho == "Approved") ?? 0;
            ViewBag.TuChoi = datCho?.Count(x => x.TrangThaiDatCho == "CancelledByAdmin") ?? 0;
            ViewBag.HomNay = datCho?.Count(x => x.NgayTao.Date == DateTime.Today) ?? 0;
            
            return View();
        }

        // POST: DatCho/Duyet/5 (chỉ Admin)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duyet(int id, string trangThai, string? lyDoTuChoi = null)
        {
            Console.WriteLine($"[DatChoController] POST Duyet, id={id}, trangThai={trangThai}, lyDoTuChoi={lyDoTuChoi}");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var result = await _datChoService.DuyetDatChoAsync(id, nguoiDung.NguoiDungId, trangThai, lyDoTuChoi);
            
            Console.WriteLine($"[DatChoController] Kết quả duyệt đặt chỗ: {(result ? "Thành công" : "Thất bại")}");
            
            if (result)
            {
                TempData["Success"] = trangThai == "Approved" ? "Phê duyệt thành công!" : "Từ chối thành công!";
            }
            else
            {
                TempData["Error"] = "Có lỗi xảy ra khi xử lý đặt chỗ.";
            }
            
            return RedirectToAction(nameof(Admin));
        }

        // GET: DatCho/LichKhaDung
        public async Task<IActionResult> LichKhaDung(int taiNguyenId, DateTime? ngay = null)
        {
            Console.WriteLine($"[DatChoController] GET LichKhaDung, taiNguyenId={taiNguyenId}, ngay={ngay}");
            var ngayXem = ngay ?? DateTime.Today;
            var lichKhaDung = await _datChoService.LayLichKhaDungAsync(taiNguyenId, ngayXem);
            var taiNguyen = await _taiNguyenService.LayTaiNguyenTheoIdAsync(taiNguyenId);
            
            ViewBag.TaiNguyen = taiNguyen;
            ViewBag.NgayXem = ngayXem;
            
            return View(lichKhaDung);
        }

        // GET: DatCho/Calendar
        public async Task<IActionResult> Calendar(int taiNguyenId, int thang = 0, int nam = 0)
        {
            Console.WriteLine($"[DatChoController] GET Calendar, taiNguyenId={taiNguyenId}, thang={thang}, nam={nam}");
            var ngayHienTai = DateTime.Today;
            if (thang == 0) thang = ngayHienTai.Month;
            if (nam == 0) nam = ngayHienTai.Year;

            var lichThang = await _datChoService.LayLichThangAsync(taiNguyenId, thang, nam);
            var taiNguyen = await _taiNguyenService.LayTaiNguyenTheoIdAsync(taiNguyenId);
            
            ViewBag.TaiNguyen = taiNguyen;
            ViewBag.Thang = thang;
            ViewBag.Nam = nam;
            
            return View(lichThang);
        }
    }
} 