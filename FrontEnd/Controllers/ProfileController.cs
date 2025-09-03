using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IAuthService _authService;
        private readonly INguoiDungService _nguoiDungService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(IAuthService authService, INguoiDungService nguoiDungService, ILogger<ProfileController> logger)
        {
            _authService = authService;
            _nguoiDungService = nguoiDungService;
            _logger = logger;
        }

        // GET: Profile/Index
        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("[ProfileController] GET Index");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            ViewBag.Email = nguoiDung.Email;
            ViewBag.Role = nguoiDung.VaiTro;
            // Không còn property MaSo, MaSinhVien, Khoa, Nganh
            return View(nguoiDung);
        }

        // GET: Profile/ChinhSua
        public async Task<IActionResult> ChinhSua()
        {
            _logger.LogInformation("[ProfileController] GET ChinhSua");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var model = new NguoiDungUpdateModel
            {
                HoTen = nguoiDung.HoTen ?? string.Empty,
                SoDienThoai = nguoiDung.SoDienThoai ?? string.Empty
            };
            return View(model);
        }

        // POST: Profile/ChinhSua
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(NguoiDungUpdateModel model)
        {
            _logger.LogInformation("[ProfileController] POST ChinhSua");
            if (ModelState.IsValid)
            {
                var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
                if (nguoiDung == null)
                {
                    return RedirectToAction("Login", "Auth");
                }
                // Chỉ cập nhật các trường còn lại
                var nguoiDungModel = new NguoiDungModel
                {
                    HoTen = model.HoTen ?? string.Empty,
                    SoDienThoai = model.SoDienThoai ?? string.Empty
                };
                var result = await _nguoiDungService.CapNhatThongTinAsync(nguoiDungModel);
                _logger.LogInformation($"[ProfileController] Kết quả cập nhật thông tin: {(result ? "Thành công" : "Thất bại")}");
                if (result)
                {
                    TempData["Success"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật thông tin.");
            }
            else
            {
                _logger.LogInformation("[ProfileController] ModelState không hợp lệ khi cập nhật thông tin");
            }
            return View(model);
        }

        // GET: Profile/DoiMatKhau
        public IActionResult DoiMatKhau()
        {
            _logger.LogInformation("[ProfileController] GET DoiMatKhau");
            return View(new DoiMatKhauModel());
        }

        // POST: Profile/DoiMatKhau
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauModel model)
        {
            _logger.LogInformation("[ProfileController] POST DoiMatKhau");
            if (ModelState.IsValid)
            {
                var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
                if (nguoiDung == null)
                {
                    return RedirectToAction("Login", "Auth");
                }
                var result = await _nguoiDungService.DoiMatKhauAsync(model);
                _logger.LogInformation($"[ProfileController] Kết quả đổi mật khẩu: {(result ? "Thành công" : "Thất bại")}");
                if (result)
                {
                    TempData["Success"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Mật khẩu cũ không đúng hoặc có lỗi xảy ra.");
            }
            else
            {
                _logger.LogInformation("[ProfileController] ModelState không hợp lệ khi đổi mật khẩu");
            }
            return View(model);
        }

        // GET: Profile/LichSuHoatDong
        public async Task<IActionResult> LichSuHoatDong(int page = 1)
        {
            _logger.LogInformation("[ProfileController] GET LichSuHoatDong");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var lichSu = await _nguoiDungService.LayLichSuHoatDongAsync(nguoiDung.NguoiDungId.ToString());
            return View(lichSu);
        }

        // GET: Profile/XacThucEmail
        public IActionResult XacThucEmail()
        {
            _logger.LogInformation("[ProfileController] GET XacThucEmail");
            return View();
        }

        // POST: Profile/GuiLaiXacThuc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiLaiXacThuc()
        {
            _logger.LogInformation("[ProfileController] POST GuiLaiXacThuc");
            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var result = await _nguoiDungService.GuiEmailXacThucAsync(nguoiDung.Email);
            _logger.LogInformation($"[ProfileController] Kết quả gửi lại xác thực: {(result ? "Thành công" : "Thất bại")}");
            if (result)
            {
                TempData["Success"] = "Đã gửi lại email xác thực! Vui lòng kiểm tra hộp thư.";
            }
            else
            {
                TempData["Error"] = "Có lỗi xảy ra khi gửi email xác thực.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Profile/XacThucEmail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacThucEmail(string maXacThuc)
        {
            _logger.LogInformation("[ProfileController] POST XacThucEmail");
            if (string.IsNullOrEmpty(maXacThuc))
            {
                _logger.LogInformation("[ProfileController] Mã xác thực rỗng");
                ModelState.AddModelError("", "Vui lòng nhập mã xác thực.");
                return View();
            }

            var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var result = await _nguoiDungService.XacThucEmailAsync(nguoiDung.Email, maXacThuc);
            _logger.LogInformation($"[ProfileController] Kết quả xác thực email: {(result ? "Thành công" : "Thất bại")}");
            
            if (result)
            {
                TempData["Success"] = "Xác thực email thành công!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Mã xác thực không đúng hoặc đã hết hạn.");
            }
            
            return View();
        }

        // GET: Profile/QuenMatKhau
        [AllowAnonymous]
        public IActionResult QuenMatKhau()
        {
            _logger.LogInformation("[ProfileController] GET QuenMatKhau");
            return View(new QuenMatKhauModel());
        }

        // POST: Profile/QuenMatKhau
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuenMatKhau(QuenMatKhauModel model)
        {
            _logger.LogInformation("[ProfileController] POST QuenMatKhau");
            if (ModelState.IsValid)
            {
                var result = await _nguoiDungService.GuiEmailQuenMatKhauAsync(model.Email);
                _logger.LogInformation($"[ProfileController] Kết quả gửi email quên mật khẩu: {(result ? "Thành công" : "Thất bại")}");
                if (result)
                {
                    TempData["Success"] = "Đã gửi email hướng dẫn đặt lại mật khẩu! Vui lòng kiểm tra hộp thư.";
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    ModelState.AddModelError("", "Email không tồn tại hoặc có lỗi xảy ra.");
                }
            }
            else
            {
                _logger.LogInformation("[ProfileController] ModelState không hợp lệ khi quên mật khẩu");
            }
            return View(model);
        }

        // GET: Profile/DatLaiMatKhau
        [AllowAnonymous]
        public IActionResult DatLaiMatKhau(string email, string maXacThuc)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(maXacThuc))
            {
                return RedirectToAction("Login", "Auth");
            }

            var model = new DatLaiMatKhauModel
            {
                Email = email,
                MaXacThuc = maXacThuc
            };
            
            return View(model);
        }

        // POST: Profile/DatLaiMatKhau
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLaiMatKhau(DatLaiMatKhauModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _nguoiDungService.DatLaiMatKhauAsync(model.Email, model.MaXacThuc, model.MatKhauMoi);
                
                if (result)
                {
                    TempData["Success"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    ModelState.AddModelError("", "Mã xác thực không đúng hoặc đã hết hạn.");
                }
            }
            return View(model);
        }
    }
}  