using DNUResourceBooker.Web.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Text;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Services
{
    public class VaiTroResponse
    {
        public bool thanhCong { get; set; }
        public List<dynamic> duLieu { get; set; } = new List<dynamic>();
    }
    public class NguoiDungService : INguoiDungService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<NguoiDungService> _logger;

        public NguoiDungService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, ILogger<NguoiDungService> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // Helper method để tự động lấy token và set authorization header
        private bool SetAuthorizationHeader()
        {
            var token = LayToken();
            Console.WriteLine($"[DEBUG] JWT Token in session: {token}");
            if (string.IsNullOrEmpty(token))
                return false;
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return true;
        }

        private string? LayToken()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                return httpContext.Session.GetString("JWTToken");
            }
            return null;
        }

        public async Task<NguoiDungModel?> LayThongTinNguoiDungAsync()
        {
            _logger.LogInformation("[NguoiDungService] LayThongTinNguoiDungAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return null;
                }
                var response = await _httpClient.GetAsync("/api/nguoidung/profile");
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[NguoiDungService] Nội dung: {Content}", content);
                    return JsonConvert.DeserializeObject<NguoiDungModel>(content);
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<bool> CapNhatThongTinAsync(NguoiDungModel model)
        {
            _logger.LogInformation("[NguoiDungService] CapNhatThongTinAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync("/api/nguoidung/cap-nhat", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> DoiMatKhauAsync(DoiMatKhauModel model)
        {
            _logger.LogInformation("[NguoiDungService] DoiMatKhauAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/nguoidung/doi-mat-khau", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> CapNhatThongTinAsync(string nguoiDungId, NguoiDungModel model)
        {
            _logger.LogInformation($"[NguoiDungService] CapNhatThongTinAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"/api/nguoidung/profile", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> DoiMatKhauAsync(string nguoiDungId, DoiMatKhauModel model)
        {
            _logger.LogInformation($"[NguoiDungService] DoiMatKhauAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"/api/nguoidung/doi-mat-khau", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<List<dynamic>> LayLichSuHoatDongAsync(string nguoiDungId)
        {
            _logger.LogInformation($"[NguoiDungService] LayLichSuHoatDongAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return new List<dynamic>();
                }
                var response = await _httpClient.GetAsync($"/api/nguoidung/lich-su");
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[NguoiDungService] Nội dung: {Content}", content);
                    return JsonConvert.DeserializeObject<List<dynamic>>(content) ?? new List<dynamic>();
                }
                return new List<dynamic>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return new List<dynamic>();
            }
        }

        public async Task<bool> GuiEmailXacThucAsync(string nguoiDungId)
        {
            _logger.LogInformation($"[NguoiDungService] GuiEmailXacThucAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }
                var response = await _httpClient.PostAsync($"/api/nguoidung/gui-email-xac-thuc", null);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> XacThucEmailAsync(string nguoiDungId, string token)
        {
            _logger.LogInformation($"[NguoiDungService] XacThucEmailAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }
                var model = new { Token = token };
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"/api/nguoidung/xac-thuc-email", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> GuiEmailQuenMatKhauAsync(string email)
        {
            _logger.LogInformation($"[NguoiDungService] GuiEmailQuenMatKhauAsync (email={email})");
            try
            {
                var model = new { Email = email };
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/nguoidung/quen-mat-khau", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> DatLaiMatKhauAsync(string email, string token, string matKhauMoi)
        {
            _logger.LogInformation($"[NguoiDungService] DatLaiMatKhauAsync (email={email})");
            try
            {
                var model = new { Email = email, Token = token, MatKhauMoi = matKhauMoi };
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/nguoidung/dat-lai-mat-khau", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        // Admin User Management methods
        public async Task<dynamic?> LayDanhSachNguoiDungAsync(int page = 1, int pageSize = 10, string? searchTerm = null, int? vaiTroId = null, bool? trangThaiHoatDong = null)
        {
            _logger.LogInformation("[NguoiDungService] LayDanhSachNguoiDungAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return null;
                }

                var queryParams = new List<string>
                {
                    $"page={page}",
                    $"pageSize={pageSize}"
                };

                if (!string.IsNullOrEmpty(searchTerm))
                    queryParams.Add($"searchTerm={Uri.EscapeDataString(searchTerm)}");
                if (vaiTroId.HasValue)
                    queryParams.Add($"vaiTroId={vaiTroId.Value}");
                if (trangThaiHoatDong.HasValue)
                    queryParams.Add($"trangThaiHoatDong={trangThaiHoatDong.Value}");

                var queryString = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"/api/nguoidung/admin/danh-sach?{queryString}");
                
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<dynamic>(content);
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<NguoiDungModel?> TaoNguoiDungAsync(NguoiDungModel model)
        {
            _logger.LogInformation("[NguoiDungService] TaoNguoiDungAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return null;
                }

                var createDTO = new
                {
                    Email = model.Email,
                    HoTen = model.HoTen,
                    SoDienThoai = model.SoDienThoai
                };

                var json = JsonConvert.SerializeObject(createDTO);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/nguoidung/admin/tao", content);
                
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    if (result?.duLieu != null)
                    {
                        return JsonConvert.DeserializeObject<NguoiDungModel>(result.duLieu.ToString());
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<NguoiDungModel?> CapNhatNguoiDungAsync(int nguoiDungId, NguoiDungModel model)
        {
            _logger.LogInformation($"[NguoiDungService] CapNhatNguoiDungAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return null;
                }

                var updateDTO = new
                {
                    HoTen = model.HoTen,
                    SoDienThoai = model.SoDienThoai,
                    TrangThaiHoatDong = model.TrangThaiHoatDong
                };

                var json = JsonConvert.SerializeObject(updateDTO);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"/api/nguoidung/admin/{nguoiDungId}", content);
                
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    if (result?.duLieu != null)
                    {
                        return JsonConvert.DeserializeObject<NguoiDungModel>(result.duLieu.ToString());
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<bool> XoaNguoiDungAsync(int nguoiDungId)
        {
            _logger.LogInformation($"[NguoiDungService] XoaNguoiDungAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }

                var response = await _httpClient.DeleteAsync($"/api/nguoidung/admin/{nguoiDungId}");
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> KhoaNguoiDungAsync(int nguoiDungId)
        {
            _logger.LogInformation($"[NguoiDungService] KhoaNguoiDungAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }

                var response = await _httpClient.PostAsync($"/api/nguoidung/admin/{nguoiDungId}/khoa", null);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> MoKhoaNguoiDungAsync(int nguoiDungId)
        {
            _logger.LogInformation($"[NguoiDungService] MoKhoaNguoiDungAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }

                var response = await _httpClient.PostAsync($"/api/nguoidung/admin/{nguoiDungId}/mo-khoa", null);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> DatLaiMatKhauNguoiDungAsync(int nguoiDungId, string matKhauMoi)
        {
            _logger.LogInformation($"[NguoiDungService] DatLaiMatKhauNguoiDungAsync (nguoiDungId={nguoiDungId})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return false;
                }

                var json = JsonConvert.SerializeObject(matKhauMoi);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"/api/nguoidung/admin/{nguoiDungId}/dat-lai-mat-khau", content);
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<dynamic?> LayThongKeNguoiDungAsync()
        {
            _logger.LogInformation("[NguoiDungService] LayThongKeNguoiDungAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return null;
                }

                var response = await _httpClient.GetAsync("/api/nguoidung/admin/thong-ke");
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<dynamic>(content);
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<List<dynamic>> LayDanhSachVaiTroAsync()
        {
            _logger.LogInformation("[NguoiDungService] LayDanhSachVaiTroAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[NguoiDungService] Không có token trong session");
                    return new List<dynamic>();
                }

                var response = await _httpClient.GetAsync("/api/nguoidung/admin/vai-tro");
                _logger.LogInformation("[NguoiDungService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<VaiTroResponse>(content);
                    return result?.duLieu ?? new List<dynamic>();
                }
                return new List<dynamic>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[NguoiDungService] Lỗi: {Message}", ex.Message);
                return new List<dynamic>();
            }
        }
    }
} 