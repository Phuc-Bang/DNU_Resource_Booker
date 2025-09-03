using DNUResourceBooker.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Newtonsoft.Json;
using System.Text;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _logger = logger;
        }

        // Helper method để tự động lấy token và set authorization header
        private bool SetAuthorizationHeader()
        {
            var token = LayToken();
            if (string.IsNullOrEmpty(token))
                return false;

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return true;
        }

        public async Task<bool> DangNhapAsync(LoginModel model)
        {
            try
            {
                _logger.LogInformation("[AuthService] Đang gửi request đăng nhập với email: {Email}", model.Email);
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/auth/dang-nhap", content);
                _logger.LogInformation("[AuthService] Nhận response: StatusCode={StatusCode}", response.StatusCode);
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("[AuthService] Nội dung response: {ResponseContent}", responseContent);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<JObject>(responseContent);
                    // Chấp nhận cả 'DuLieu' và 'duLieu' (phân biệt hoa thường)
                    var tokenJToken = result?["DuLieu"] ?? result?["duLieu"];
                    if (tokenJToken != null)
                    {
                        var httpContext = _httpContextAccessor.HttpContext;
                        if (httpContext != null)
                        {
                            var tokenString = tokenJToken.ToString();
                            var session = httpContext.Session;
                            session.SetString("JWTToken", tokenString);
                            _logger.LogInformation("[AuthService] Đăng nhập thành công, token đã lưu vào session.");
                        }
                        return true;
                    }
                    else
                    {
                        _logger.LogWarning("[AuthService] Đăng nhập thất bại: Không có trường DuLieu hoặc duLieu (token) trong response.");
                    }
                }
                else
                {
                    _logger.LogWarning("[AuthService] Đăng nhập thất bại: StatusCode={StatusCode}, Nội dung={ResponseContent}", response.StatusCode, responseContent);
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AuthService] Lỗi khi đăng nhập: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> DangKyAsync(RegisterModel model)
        {
            try
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/auth/dang-ky", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public Task<bool> DangXuatAsync()
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    httpContext.Session.Remove("JWTToken");
                }
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public async Task<bool> QuenMatKhauAsync(string email)
        {
            try
            {
                var model = new { Email = email };
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/auth/quen-mat-khau", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DoiMatKhauAsync(DoiMatKhauModel model)
        {
            try
            {
                if (!SetAuthorizationHeader())
                    return false;

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/auth/dat-lai-mat-khau", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<NguoiDungModel?> LayThongTinNguoiDungAsync()
        {
            try
            {
                if (!SetAuthorizationHeader())
                    return null;

                var response = await _httpClient.GetAsync("/api/nguoidung/profile");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<NguoiDungModel>(content);
                }
                
                return null;
            }
            catch
            {
                return null;
            }
        }

        public bool KiemTraDangNhap()
        {
            var token = LayToken();
            return !string.IsNullOrEmpty(token);
        }

        public string? LayToken()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                return httpContext.Session.GetString("JWTToken");
            }
            return null;
        }
    }
} 