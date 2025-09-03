using DNUResourceBooker.Web.Models;
using DNUResourceBooker.Web.Services.Shared;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Text;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.Web.Services
{
    public class DatChoService : IDatChoService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DatChoService> _logger;

        public DatChoService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, ILogger<DatChoService> logger)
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

        public async Task<List<DatChoModel>> LayDanhSachDatChoAsync()
        {
            _logger.LogInformation("[DatChoService] LayDanhSachDatChoAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return new List<DatChoModel>();
                }
                var response = await _httpClient.GetAsync("/api/datcho");
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[DatChoService] API Response: {Content}", content);
                    var wrapper = JsonConvert.DeserializeObject<ServiceResponse<List<dynamic>>>(content);
                    if (wrapper?.DuLieu != null)
                    {
                        _logger.LogInformation("[DatChoService] Số lượng items từ API: {Count}", wrapper.DuLieu.Count);
                        if (wrapper.DuLieu.Any())
                        {
                            var firstItem = wrapper.DuLieu.First();
                            _logger.LogInformation("[DatChoService] Item đầu tiên: {Item}", (string)JsonConvert.SerializeObject(firstItem));
                        }
                        return wrapper.DuLieu.Select(item => new DatChoModel
                        {
                            Id = (int?)item.LichTaiNguyenId ?? 0,
                            LichTaiNguyenId = (int?)item.LichTaiNguyenId ?? 0,
                            NguoiDungId = (int?)item.NguoiDungId ?? 0,
                            TaiNguyenId = (int?)item.TaiNguyenId ?? 0,
                            ThoiGianBatDau = (DateTime?)item.ThoiGianBatDau ?? DateTime.MinValue,
                            ThoiGianKetThuc = (DateTime?)item.ThoiGianKetThuc ?? DateTime.MinValue,
                            MucDichSuDung = (string?)item.MucDichSuDung ?? "",
                            GhiChu = (string?)item.GhiChu ?? "",
                            TrangThai = (string?)item.TrangThaiDatCho ?? "Pending",
                            TrangThaiDatCho = (string?)item.TrangThaiDatCho ?? "Pending",
                            NgayTao = (DateTime?)item.NgayTao ?? DateTime.MinValue,
                            NgayDuyet = (DateTime?)item.NgayDuyet,
                            LyDoTuChoi = (string?)item.LyDoTuChoi,
                            HoTenNguoiDat = (string?)item.HoTenNguoiDat ?? "",
                            EmailNguoiDat = (string?)item.EmailNguoiDat ?? "",
                            TenTaiNguyen = (string?)item.TenTaiNguyen ?? "",
                            ViTriTaiNguyen = (string?)item.ViTriTaiNguyen ?? "",
                            TenLoaiTaiNguyen = (string?)item.TenLoaiTaiNguyen ?? "",
                            HoTenNguoiDuyet = (string?)item.HoTenNguoiDuyet
                        }).ToList();
                    }
                    return new List<DatChoModel>();
                }
                return new List<DatChoModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return new List<DatChoModel>();
            }
        }

        public async Task<List<DatChoModel>> LayDatChoGanDayAsync()
        {
            _logger.LogInformation("[DatChoService] LayDatChoGanDayAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return new List<DatChoModel>();
                }
                var response = await _httpClient.GetAsync("/api/datcho/gan-day");
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[DatChoService] API Response: {Content}", content);
                    // API trả về trực tiếp list cho endpoint này
                    var data = JsonConvert.DeserializeObject<List<dynamic>>(content);
                    if (data != null)
                    {
                        return data.Select(item => new DatChoModel
                        {
                            Id = (int?)item.LichTaiNguyenId ?? 0,
                            LichTaiNguyenId = (int?)item.LichTaiNguyenId ?? 0,
                            NguoiDungId = (int?)item.NguoiDungId ?? 0,
                            TaiNguyenId = (int?)item.TaiNguyenId ?? 0,
                            ThoiGianBatDau = (DateTime?)item.ThoiGianBatDau ?? DateTime.MinValue,
                            ThoiGianKetThuc = (DateTime?)item.ThoiGianKetThuc ?? DateTime.MinValue,
                            MucDichSuDung = (string?)item.MucDichSuDung ?? "",
                            GhiChu = (string?)item.GhiChu ?? "",
                            TrangThai = (string?)item.TrangThaiDatCho ?? "Pending",
                            TrangThaiDatCho = (string?)item.TrangThaiDatCho ?? "Pending",
                            NgayTao = (DateTime?)item.NgayTao ?? DateTime.MinValue,
                            NgayDuyet = (DateTime?)item.NgayDuyet,
                            LyDoTuChoi = (string?)item.LyDoTuChoi,
                            HoTenNguoiDat = (string?)item.HoTenNguoiDat ?? "",
                            EmailNguoiDat = (string?)item.EmailNguoiDat ?? "",
                            TenTaiNguyen = (string?)item.TenTaiNguyen ?? "",
                            ViTriTaiNguyen = (string?)item.ViTriTaiNguyen ?? "",
                            TenLoaiTaiNguyen = (string?)item.TenLoaiTaiNguyen ?? "",
                            HoTenNguoiDuyet = (string?)item.HoTenNguoiDuyet
                        }).ToList();
                    }
                    return new List<DatChoModel>();
                }
                return new List<DatChoModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return new List<DatChoModel>();
            }
        }

        public async Task<DatChoModel?> LayDatChoTheoIdAsync(int id)
        {
            _logger.LogInformation("[DatChoService] LayDatChoTheoIdAsync (id={Id})", id);
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return null;
                }
                var response = await _httpClient.GetAsync($"/api/datcho/{id}");
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[DatChoService] API Response: {Content}", content);
                    var wrapper = JsonConvert.DeserializeObject<ServiceResponse<dynamic>>(content);
                    if (wrapper?.DuLieu != null)
                    {
                        var item = wrapper.DuLieu;
                        return new DatChoModel
                        {
                            Id = (int?)item.LichTaiNguyenId ?? 0,
                            LichTaiNguyenId = (int?)item.LichTaiNguyenId ?? 0,
                            NguoiDungId = (int?)item.NguoiDungId ?? 0,
                            TaiNguyenId = (int?)item.TaiNguyenId ?? 0,
                            ThoiGianBatDau = (DateTime?)item.ThoiGianBatDau ?? DateTime.MinValue,
                            ThoiGianKetThuc = (DateTime?)item.ThoiGianKetThuc ?? DateTime.MinValue,
                            MucDichSuDung = (string?)item.MucDichSuDung ?? "",
                            GhiChu = (string?)item.GhiChu ?? "",
                            TrangThai = (string?)item.TrangThaiDatCho ?? "Pending",
                            TrangThaiDatCho = (string?)item.TrangThaiDatCho ?? "Pending",
                            NgayTao = (DateTime?)item.NgayTao ?? DateTime.MinValue,
                            NgayDuyet = (DateTime?)item.NgayDuyet,
                            LyDoTuChoi = (string?)item.LyDoTuChoi,
                            HoTenNguoiDat = (string?)item.HoTenNguoiDat ?? "",
                            EmailNguoiDat = (string?)item.EmailNguoiDat ?? "",
                            TenTaiNguyen = (string?)item.TenTaiNguyen ?? "",
                            ViTriTaiNguyen = (string?)item.ViTriTaiNguyen ?? "",
                            TenLoaiTaiNguyen = (string?)item.TenLoaiTaiNguyen ?? "",
                            HoTenNguoiDuyet = (string?)item.HoTenNguoiDuyet
                        };
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<bool> TaoDatChoAsync(DatChoCreateModel model)
        {
            _logger.LogInformation("[DatChoService] TaoDatChoAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return false;
                }
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/datcho/dat-cho", content);
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<bool> HuyDatChoAsync(int id)
        {
            _logger.LogInformation("[DatChoService] HuyDatChoAsync (id={Id})", id);
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return false;
                }
                var response = await _httpClient.PostAsync($"/api/datcho/{id}/huy", null);
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<List<DatChoModel>> LayLichSuDatChoAsync()
        {
            _logger.LogInformation("[DatChoService] LayLichSuDatChoAsync");
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return new List<DatChoModel>();
                }
                var response = await _httpClient.GetAsync("/api/datcho/lich-cua-toi");
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[DatChoService] API Response: {Content}", content);
                    var wrapper = JsonConvert.DeserializeObject<ServiceResponse<List<dynamic>>>(content);
                    if (wrapper?.DuLieu != null)
                    {
                        _logger.LogInformation("[DatChoService] Số lượng items từ API: {Count}", wrapper.DuLieu.Count);
                        if (wrapper.DuLieu.Any())
                        {
                            var firstItem = wrapper.DuLieu.First();
                            _logger.LogInformation("[DatChoService] Item đầu tiên: {Item}", (string)JsonConvert.SerializeObject(firstItem));
                        }
                        return wrapper.DuLieu.Select(item => new DatChoModel
                        {
                            Id = (int?)item.LichTaiNguyenId ?? 0,
                            LichTaiNguyenId = (int?)item.LichTaiNguyenId ?? 0,
                            NguoiDungId = (int?)item.NguoiDungId ?? 0,
                            TaiNguyenId = (int?)item.TaiNguyenId ?? 0,
                            ThoiGianBatDau = (DateTime?)item.ThoiGianBatDau ?? DateTime.MinValue,
                            ThoiGianKetThuc = (DateTime?)item.ThoiGianKetThuc ?? DateTime.MinValue,
                            MucDichSuDung = (string?)item.MucDichSuDung ?? "",
                            GhiChu = (string?)item.GhiChu ?? "",
                            TrangThai = (string?)item.TrangThaiDatCho ?? "Pending",
                            TrangThaiDatCho = (string?)item.TrangThaiDatCho ?? "Pending",
                            NgayTao = (DateTime?)item.NgayTao ?? DateTime.MinValue,
                            NgayDuyet = (DateTime?)item.NgayDuyet,
                            LyDoTuChoi = (string?)item.LyDoTuChoi,
                            HoTenNguoiDat = (string?)item.HoTenNguoiDat ?? "",
                            EmailNguoiDat = (string?)item.EmailNguoiDat ?? "",
                            TenTaiNguyen = (string?)item.TenTaiNguyen ?? "",
                            ViTriTaiNguyen = (string?)item.ViTriTaiNguyen ?? "",
                            TenLoaiTaiNguyen = (string?)item.TenLoaiTaiNguyen ?? "",
                            HoTenNguoiDuyet = (string?)item.HoTenNguoiDuyet
                        }).ToList();
                    }
                    return new List<DatChoModel>();
                }
                return new List<DatChoModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return new List<DatChoModel>();
            }
        }

        public async Task<List<DatChoModel>> LayTatCaDatChoAsync(int page, string? trangThai)
        {
            _logger.LogInformation("[DatChoService] LayTatCaDatChoAsync (page={Page}, trangThai={TrangThai})", page, trangThai);
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return new List<DatChoModel>();
                }

                var queryString = $"page={page}";
                if (!string.IsNullOrEmpty(trangThai))
                    queryString += $"&trangThai={Uri.EscapeDataString(trangThai)}";

                var response = await _httpClient.GetAsync($"/api/datcho/admin?{queryString}");
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[DatChoService] API Response: {Content}", content);
                    var wrapper = JsonConvert.DeserializeObject<ServiceResponse<List<dynamic>>>(content);
                    if (wrapper?.DuLieu != null)
                    {
                        _logger.LogInformation("[DatChoService] Số lượng items từ API: {Count}", wrapper.DuLieu.Count);
                        if (wrapper.DuLieu.Any())
                        {
                            var firstItem = wrapper.DuLieu.First();
                            _logger.LogInformation("[DatChoService] Item đầu tiên: {Item}", (string)JsonConvert.SerializeObject(firstItem));
                        }
                        return wrapper.DuLieu.Select(item => new DatChoModel
                        {
                            Id = (int?)item.LichTaiNguyenId ?? 0,
                            LichTaiNguyenId = (int?)item.LichTaiNguyenId ?? 0,
                            NguoiDungId = (int?)item.NguoiDungId ?? 0,
                            TaiNguyenId = (int?)item.TaiNguyenId ?? 0,
                            ThoiGianBatDau = (DateTime?)item.ThoiGianBatDau ?? DateTime.MinValue,
                            ThoiGianKetThuc = (DateTime?)item.ThoiGianKetThuc ?? DateTime.MinValue,
                            MucDichSuDung = (string?)item.MucDichSuDung ?? "",
                            GhiChu = (string?)item.GhiChu ?? "",
                            TrangThai = (string?)item.TrangThaiDatCho ?? "Pending",
                            TrangThaiDatCho = (string?)item.TrangThaiDatCho ?? "Pending",
                            NgayTao = (DateTime?)item.NgayTao ?? DateTime.MinValue,
                            NgayDuyet = (DateTime?)item.NgayDuyet,
                            LyDoTuChoi = (string?)item.LyDoTuChoi,
                            HoTenNguoiDat = (string?)item.HoTenNguoiDat ?? "",
                            EmailNguoiDat = (string?)item.EmailNguoiDat ?? "",
                            TenTaiNguyen = (string?)item.TenTaiNguyen ?? "",
                            ViTriTaiNguyen = (string?)item.ViTriTaiNguyen ?? "",
                            TenLoaiTaiNguyen = (string?)item.TenLoaiTaiNguyen ?? "",
                            HoTenNguoiDuyet = (string?)item.HoTenNguoiDuyet
                        }).ToList();
                    }
                    return new List<DatChoModel>();
                }
                
                return new List<DatChoModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return new List<DatChoModel>();
            }
        }

        public async Task<bool> DuyetDatChoAsync(int id, int nguoiDungId, string trangThai, string? lyDoTuChoi)
        {
            _logger.LogInformation("[DatChoService] DuyetDatChoAsync (id={Id}, trangThai={TrangThai})", id, trangThai);
            try
            {
                if (!SetAuthorizationHeader())
                {
                    _logger.LogWarning("[DatChoService] Không có token trong session");
                    return false;
                }

                var model = new { trangThaiDatCho = trangThai, lyDoTuChoi = lyDoTuChoi };
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"/api/datcho/{id}/duyet", content);
                _logger.LogInformation("[DatChoService] Response: {StatusCode}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DatChoService] Lỗi: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<List<dynamic>> LayLichKhaDungAsync(int taiNguyenId, DateTime ngay)
        {
            try
            {
                if (!SetAuthorizationHeader())
                    return new List<dynamic>();

                var response = await _httpClient.GetAsync("/api/datcho/lich-kha-dung");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<dynamic>>(content) ?? new List<dynamic>();
                }
                
                return new List<dynamic>();
            }
            catch
            {
                return new List<dynamic>();
            }
        }

        public async Task<List<dynamic>> LayLichThangAsync(int taiNguyenId, int thang, int nam)
        {
            try
            {
                if (!SetAuthorizationHeader())
                    return new List<dynamic>();

                var response = await _httpClient.GetAsync($"/api/datcho/lich-thang/{taiNguyenId}?thang={thang}&nam={nam}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<dynamic>>(content) ?? new List<dynamic>();
                }
                
                return new List<dynamic>();
            }
            catch
            {
                return new List<dynamic>();
            }
        }
    }
} 