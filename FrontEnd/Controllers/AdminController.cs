using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DNUResourceBooker.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly INguoiDungService _nguoiDungService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(INguoiDungService nguoiDungService, ILogger<AdminController> logger)
        {
            _nguoiDungService = nguoiDungService;
            _logger = logger;
        }

        // GET: Admin/Index - Redirect to Dashboard
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                _logger.LogInformation("[AdminController] Dashboard - Loading admin dashboard");

                // Lấy thống kê người dùng
                var userStats = await _nguoiDungService.LayThongKeNguoiDungAsync();
                if (userStats != null)
                {
                    ViewBag.TongNguoiDung = userStats.TongNguoiDung;
                    ViewBag.NguoiDungMoi = userStats.NguoiDungMoi;
                    ViewBag.NguoiDungHoatDong = userStats.NguoiDungHoatDong;
                    ViewBag.NguoiDungBiKhoa = userStats.NguoiDungBiKhoa;
                }

                // Có thể thêm thống kê khác ở đây như đặt chỗ, tài nguyên, etc.
                ViewBag.DatChoGanDay = new List<dynamic>(); // Placeholder - cần implement service
                ViewBag.TaiNguyenTong = 0; // Placeholder
                ViewBag.DatChoChoDuyet = 0; // Placeholder

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi tải dashboard");
                TempData["Error"] = "Có lỗi xảy ra khi tải dashboard";
                return View();
            }
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users(int page = 1, int pageSize = 10, string? searchTerm = null, int? vaiTroId = null, bool? trangThaiHoatDong = null)
        {
            try
            {
                _logger.LogInformation("[AdminController] Users - Page: {Page}, SearchTerm: {SearchTerm}", page, searchTerm);

                var result = await _nguoiDungService.LayDanhSachNguoiDungAsync(page, pageSize, searchTerm, vaiTroId, trangThaiHoatDong);
                
                if (result != null)
                {
                    ViewBag.Users = result.nguoiDungs;
                    ViewBag.TotalUsers = result.totalCount;
                    ViewBag.CurrentPage = page;
                    ViewBag.PageSize = pageSize;
                    ViewBag.TotalPages = result.totalPages;
                    ViewBag.SearchTerm = searchTerm;
                    ViewBag.VaiTroId = vaiTroId;
                    ViewBag.TrangThaiHoatDong = trangThaiHoatDong;
                }
                else
                {
                    ViewBag.Users = new List<dynamic>();
                    ViewBag.TotalUsers = 0;
                }

                // Get roles for filter
                var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                ViewBag.VaiTros = vaiTros;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi lấy danh sách người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi tải danh sách người dùng";
                return View();
            }
        }

        // GET: Admin/CreateUser
        public async Task<IActionResult> CreateUser()
        {
            try
            {
                var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                ViewBag.VaiTros = vaiTros;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi tải form tạo người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi tải form";
                return RedirectToAction(nameof(Users));
            }
        }

        // POST: Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(NguoiDungModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                    ViewBag.VaiTros = vaiTros;
                    return View(model);
                }

                var result = await _nguoiDungService.TaoNguoiDungAsync(model);
                if (result != null)
                {
                    TempData["Success"] = "Tạo người dùng thành công";
                    return RedirectToAction(nameof(Users));
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi tạo người dùng";
                    var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                    ViewBag.VaiTros = vaiTros;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi tạo người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi tạo người dùng";
                var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                ViewBag.VaiTros = vaiTros;
                return View(model);
            }
        }

        // GET: Admin/EditUser/{id}
        public async Task<IActionResult> EditUser(int id)
        {
            try
            {
                var result = await _nguoiDungService.LayDanhSachNguoiDungAsync(1, 1000);
                dynamic? user = null;
                
                if (result?.nguoiDungs != null)
                {
                    foreach (var u in result.nguoiDungs)
                    {
                        if (u.nguoiDungId == id)
                        {
                            user = u;
                            break;
                        }
                    }
                }
                
                if (user == null)
                {
                    TempData["Error"] = "Không tìm thấy người dùng";
                    return RedirectToAction(nameof(Users));
                }

                var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                ViewBag.VaiTros = vaiTros;

                var model = new NguoiDungModel
                {
                    NguoiDungId = user.nguoiDungId,
                    HoTen = user.hoTen,
                    Email = user.email,
                    SoDienThoai = user.soDienThoai ?? "",
                    VaiTro = user.tenVaiTro ?? "",
                    TrangThaiHoatDong = user.trangThaiHoatDong ?? true,
                    EmailDaXacThuc = user.daXacThucEmail ?? false
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi tải form chỉnh sửa người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi tải form";
                return RedirectToAction(nameof(Users));
            }
        }

        // POST: Admin/EditUser/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, NguoiDungModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                    ViewBag.VaiTros = vaiTros;
                    return View(model);
                }

                var result = await _nguoiDungService.CapNhatNguoiDungAsync(id, model);
                if (result != null)
                {
                    TempData["Success"] = "Cập nhật người dùng thành công";
                    return RedirectToAction(nameof(Users));
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi cập nhật người dùng";
                    var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                    ViewBag.VaiTros = vaiTros;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi cập nhật người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi cập nhật người dùng";
                var vaiTros = await _nguoiDungService.LayDanhSachVaiTroAsync();
                ViewBag.VaiTros = vaiTros;
                return View(model);
            }
        }

        // POST: Admin/LockUser/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LockUser(int id)
        {
            try
            {
                var result = await _nguoiDungService.KhoaNguoiDungAsync(id);
                if (result)
                {
                    TempData["Success"] = "Khóa người dùng thành công";
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi khóa người dùng";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi khóa người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi khóa người dùng";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/UnlockUser/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnlockUser(int id)
        {
            try
            {
                var result = await _nguoiDungService.MoKhoaNguoiDungAsync(id);
                if (result)
                {
                    TempData["Success"] = "Mở khóa người dùng thành công";
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi mở khóa người dùng";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi mở khóa người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi mở khóa người dùng";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/DeleteUser/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _nguoiDungService.XoaNguoiDungAsync(id);
                if (result)
                {
                    TempData["Success"] = "Xóa người dùng thành công";
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi xóa người dùng";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi xóa người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi xóa người dùng";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/ResetPassword/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string newPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(newPassword))
                {
                    TempData["Error"] = "Mật khẩu mới không được để trống";
                    return RedirectToAction(nameof(Users));
                }

                var result = await _nguoiDungService.DatLaiMatKhauNguoiDungAsync(id, newPassword);
                if (result)
                {
                    TempData["Success"] = "Đặt lại mật khẩu thành công";
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi đặt lại mật khẩu";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi đặt lại mật khẩu");
                TempData["Error"] = "Có lỗi xảy ra khi đặt lại mật khẩu";
            }

            return RedirectToAction(nameof(Users));
        }

        // GET: Admin/UserStats
        public async Task<IActionResult> UserStats()
        {
            try
            {
                var stats = await _nguoiDungService.LayThongKeNguoiDungAsync();
                ViewBag.Stats = stats;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AdminController] Lỗi khi lấy thống kê người dùng");
                TempData["Error"] = "Có lỗi xảy ra khi tải thống kê";
                return View();
            }
        }

        // GET: Admin/Settings
        public IActionResult Settings()
        {
            // Có thể truyền thêm ViewBag nếu cần
            return View();
        }
    }
} 