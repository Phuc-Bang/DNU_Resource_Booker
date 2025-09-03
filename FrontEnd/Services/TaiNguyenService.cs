using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services.Shared;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Text;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Services
{
    public class TaiNguyenService : ITaiNguyenService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<TaiNguyenService> _logger;

        public TaiNguyenService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, ILogger<TaiNguyenService> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // Helper method để tự động lấy token và set authorization header
        private bool SetAuthorizationHeader()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var token = httpContext?.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
                return false;

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return true;
        }

        public async Task<List<TaiNguyenModel>> LayDanhSachTaiNguyenAsync()
        {
            _logger.LogInformation("[TaiNguyenService] LayDanhSachTaiNguyenAsync");
            try
            {
                var response = await _httpClient.GetAsync("/api/TaiNguyen");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    // API trả về ServiceResponse<List<TaiNguyenDTO>> nên cần lấy .DuLieu
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<List<TaiNguyenModel>>>(content);
                    return apiResponse?.DuLieu ?? new List<TaiNguyenModel>();
                }
                return new List<TaiNguyenModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<TaiNguyenModel>();
            }
        }

        public async Task<TaiNguyenModel?> LayTaiNguyenTheoIdAsync(int id)
        {
            _logger.LogInformation("[TaiNguyenService] LayTaiNguyenTheoIdAsync (id={Id})", id);
            try
            {
                var response = await _httpClient.GetAsync($"/api/TaiNguyen/{id}");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<TaiNguyenModel>>(content);
                    return apiResponse?.DuLieu;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<TaiNguyenModel?> LayTaiNguyenChiTietAsync(int id)
        {
            _logger.LogInformation("[TaiNguyenService] LayTaiNguyenChiTietAsync (id={Id})", id);
            try
            {
                var response = await _httpClient.GetAsync($"/api/TaiNguyen/{id}/chitiet");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<TaiNguyenModel>>(content);
                    return apiResponse?.DuLieu;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<List<LichTaiNguyenModel>> LayLichSuDatChoAsync(int taiNguyenId, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            _logger.LogInformation("[TaiNguyenService] LayLichSuDatChoAsync (taiNguyenId={TaiNguyenId})", taiNguyenId);
            try
            {
                var queryString = $"taiNguyenId={taiNguyenId}";
                if (tuNgay.HasValue)
                    queryString += $"&tuNgay={tuNgay.Value:yyyy-MM-dd}";
                if (denNgay.HasValue)
                    queryString += $"&denNgay={denNgay.Value:yyyy-MM-dd}";

                var response = await _httpClient.GetAsync($"/api/TaiNguyen/{taiNguyenId}/lichsu?{queryString}");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<List<LichTaiNguyenModel>>>(content);
                    return apiResponse?.DuLieu ?? new List<LichTaiNguyenModel>();
                }
                return new List<LichTaiNguyenModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<LichTaiNguyenModel>();
            }
        }

        public async Task<Dictionary<string, object>> LayThongKeTaiNguyenAsync(int taiNguyenId)
        {
            _logger.LogInformation("[TaiNguyenService] LayThongKeTaiNguyenAsync (taiNguyenId={TaiNguyenId})", taiNguyenId);
            try
            {
                var response = await _httpClient.GetAsync($"/api/TaiNguyen/{taiNguyenId}/thongke");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<Dictionary<string, object>>>(content);
                    return apiResponse?.DuLieu ?? new Dictionary<string, object>();
                }
                return new Dictionary<string, object>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new Dictionary<string, object>();
            }
        }

        public async Task<List<TaiNguyenModel>> TimKiemTaiNguyenAsync(TaiNguyenSearchModel searchModel)
        {
            _logger.LogInformation("[TaiNguyenService] TimKiemTaiNguyenAsync");
            try
            {
                var queryString = $"searchTerm={Uri.EscapeDataString(searchModel.SearchTerm ?? "")}&loaiTaiNguyenId={searchModel.LoaiTaiNguyenId}&khaDung={searchModel.KhaDung}";
                var response = await _httpClient.GetAsync($"/api/TaiNguyen/timkiem?{queryString}");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    // API trả về ServiceResponse<List<TaiNguyenDTO>> nên cần lấy .DuLieu
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<List<TaiNguyenModel>>>(content);
                    return apiResponse?.DuLieu ?? new List<TaiNguyenModel>();
                }
                return new List<TaiNguyenModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<TaiNguyenModel>();
            }
        }

        public async Task<List<TaiNguyenModel>> LayTaiNguyenPhoBienAsync()
        {
            _logger.LogInformation("[TaiNguyenService] LayTaiNguyenPhoBienAsync");
            try
            {
                var response = await _httpClient.GetAsync("/api/tainguyen/phobien");
                
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    return JsonConvert.DeserializeObject<List<TaiNguyenModel>>(content) ?? new List<TaiNguyenModel>();
                }
                
                return new List<TaiNguyenModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<TaiNguyenModel>();
            }
        }

        public async Task<bool> KiemTraTaiNguyenKhaDungAsync(int taiNguyenId, DateTime ngay, TimeSpan batDau, TimeSpan ketThuc)
        {
            _logger.LogInformation($"[TaiNguyenService] KiemTraTaiNguyenKhaDungAsync (taiNguyenId={taiNguyenId}, ngay={ngay}, batDau={batDau}, ketThuc={ketThuc})");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[TaiNguyenService] Không có token trong session");
                    return false;
                }
                var queryString = $"taiNguyenId={taiNguyenId}&ngay={ngay:yyyy-MM-dd}&batDau={batDau:hh\\:mm}&ketThuc={ketThuc:hh\\:mm}";
                var response = await _httpClient.GetAsync($"/api/tainguyen/kiemtra-khadung?{queryString}");
                
                _logger.LogInformation($"[TaiNguyenService] Response: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<List<dynamic>> LayDanhSachLoaiTaiNguyenAsync()
        {
            _logger.LogInformation("[TaiNguyenService] LayDanhSachLoaiTaiNguyenAsync");
            try
            {
                var response = await _httpClient.GetAsync("/api/tainguyen/loai");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    var apiResponse = JsonConvert.DeserializeObject<ServiceResponse<List<dynamic>>>(content);
                    return apiResponse?.DuLieu ?? new List<dynamic>();
                }
                return new List<dynamic>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<dynamic>();
            }
        }

        public async Task<List<dynamic>> LayLichDatCuaTaiNguyenAsync(int taiNguyenId)
        {
            _logger.LogInformation($"[TaiNguyenService] LayLichDatCuaTaiNguyenAsync (taiNguyenId={taiNguyenId})");
            try
            {
                var response = await _httpClient.GetAsync($"/api/tainguyen/{taiNguyenId}/lich");
                
                _logger.LogInformation($"[TaiNguyenService] Response: {response.StatusCode}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    return JsonConvert.DeserializeObject<List<dynamic>>(content) ?? new List<dynamic>();
                }
                
                return new List<dynamic>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<dynamic>();
            }
        }

        public async Task<List<TaiNguyenModel>> LayTatCaTaiNguyenAsync()
        {
            _logger.LogInformation("[TaiNguyenService] LayTatCaTaiNguyenAsync");
            try
            {
                var response = await _httpClient.GetAsync("/api/TaiNguyen");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("[TaiNguyenService] Nội dung: {Content}", content);
                    var wrapper = JsonConvert.DeserializeObject<ServiceResponse<List<TaiNguyenModel>>>(content);
                    return wrapper?.DuLieu ?? new List<TaiNguyenModel>();
                }
                return new List<TaiNguyenModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return new List<TaiNguyenModel>();
            }
        }

        public async Task<bool> ThemTaiNguyenAsync(TaiNguyenCreateModel model)
        {
            _logger.LogInformation("[TaiNguyenService] ThemTaiNguyenAsync");
            try
            {
                if (!SetAuthorizationHeader())
                    return false;

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/tainguyen", content);
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> CapNhatTaiNguyenAsync(int id, TaiNguyenUpdateModel model)
        {
            _logger.LogInformation("[TaiNguyenService] CapNhatTaiNguyenAsync (id={Id})", id);
            try
            {
                if (!SetAuthorizationHeader())
                    return false;

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/tainguyen/{id}", content);
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> XoaTaiNguyenAsync(int id)
        {
            _logger.LogInformation("[TaiNguyenService] XoaTaiNguyenAsync (id={Id})", id);
            try
            {
                if (!SetAuthorizationHeader())
                    return false;

                var response = await _httpClient.DeleteAsync($"/api/tainguyen/{id}");
                _logger.LogInformation("[TaiNguyenService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TaiNguyenService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }
    }
} 