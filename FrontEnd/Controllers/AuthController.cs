using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt; // Thêm using này
using System.Linq; // Thêm using này

namespace DNUResourceBooker.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            _logger.LogInformation("[AuthController] GET Login");
            if (_authService.KiemTraDangNhap())
            {
                _logger.LogInformation("[AuthController] Đã đăng nhập, chuyển về Home");
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            _logger.LogInformation("[AuthController] POST Login với email: {Email}", model.Email);
            if (ModelState.IsValid)
            {
                var result = await _authService.DangNhapAsync(model);
                _logger.LogInformation("[AuthController] Kết quả đăng nhập: {Result}", result ? "Thành công" : "Thất bại");
                if (result)
                {
                    // Lấy thông tin người dùng để tạo claims
                    var nguoiDung = await _authService.LayThongTinNguoiDungAsync();
                    var token = _authService.LayToken();

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, nguoiDung?.HoTen ?? model.Email),
                        new Claim(ClaimTypes.Email, model.Email)
                    };

                    // Giải mã JWT để lấy role
                    if (!string.IsNullOrEmpty(token))
                    {
                        var handler = new JwtSecurityTokenHandler();
                        var jwt = handler.ReadJwtToken(token);
                        var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role");
                        if (roleClaim != null)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, roleClaim.Value));
                        }
                    }

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                }
            }
            else
            {
                _logger.LogWarning("[AuthController] ModelState không hợp lệ khi đăng nhập");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            _logger.LogInformation("[AuthController] GET Register");
            if (_authService.KiemTraDangNhap())
            {
                _logger.LogInformation("[AuthController] Đã đăng nhập, chuyển về Home");
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            _logger.LogInformation("[AuthController] POST Register với email: {Email}", model.Email);
            if (ModelState.IsValid)
            {
                var result = await _authService.DangKyAsync(model);
                _logger.LogInformation("[AuthController] Kết quả đăng ký: {Result}", result ? "Thành công" : "Thất bại");
                if (result)
                {
                    TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng kiểm tra email để xác thực tài khoản.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Đăng ký thất bại. Vui lòng thử lại.");
                }
            }
            else
            {
                _logger.LogWarning("[AuthController] ModelState không hợp lệ khi đăng ký");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            _logger.LogInformation("[AuthController] POST Logout");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await _authService.DangXuatAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            _logger.LogInformation("[AuthController] GET ForgotPassword");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            _logger.LogInformation("[AuthController] POST ForgotPassword với email: {Email}", email);
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("[AuthController] Email rỗng khi quên mật khẩu");
                ModelState.AddModelError("Email", "Email là bắt buộc");
                return View();
            }

            var result = await _authService.QuenMatKhauAsync(email);
            _logger.LogInformation("[AuthController] Kết quả quên mật khẩu: {Result}", result ? "Thành công" : "Thất bại");
            if (result)
            {
                TempData["SuccessMessage"] = "Email khôi phục mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư.";
            }
            else
            {
                ModelState.AddModelError("", "Không thể gửi email khôi phục. Vui lòng thử lại.");
            }

            return View();
        }
    }
} 