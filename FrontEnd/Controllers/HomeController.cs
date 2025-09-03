using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ITaiNguyenService _taiNguyenService;
        private readonly IDatChoService _datChoService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IAuthService authService, ITaiNguyenService taiNguyenService, IDatChoService datChoService, ILogger<HomeController> logger)
        {
            _authService = authService;
            _taiNguyenService = taiNguyenService;
            _datChoService = datChoService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("[HomeController] Truy cập Index lúc {Time}", DateTime.Now);

            // Nếu đăng nhập thì lấy thông tin người dùng và đặt chỗ gần đây
            if (_authService.KiemTraDangNhap())
            {
                var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
                _logger.LogInformation("[HomeController] Lấy thông tin người dùng thành công: {User}", nguoiDung?.HoTen);
                ViewBag.NguoiDung = nguoiDung;

                var datChoGanDay = await _datChoService.LayDatChoGanDayAsync();
                _logger.LogInformation("[HomeController] Lấy danh sách đặt chỗ gần đây thành công. Số lượng: {Count}", datChoGanDay?.Count ?? 0);
                ViewBag.DatChoGanDay = datChoGanDay;
            }
            else
            {
                ViewBag.NguoiDung = null;
                ViewBag.DatChoGanDay = null;
            }

            // Luôn lấy tài nguyên phổ biến cho cả khách và người dùng
            var taiNguyenPhoBien = await _taiNguyenService.LayTaiNguyenPhoBienAsync();
            _logger.LogInformation("[HomeController] Lấy tài nguyên phổ biến thành công. Số lượng: {Count}", taiNguyenPhoBien?.Count ?? 0);
            ViewBag.TaiNguyenPhoBien = taiNguyenPhoBien;

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
} 