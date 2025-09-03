using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DNUResourceBooker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly INguoiDungService _nguoiDungService;
        private readonly ITaiNguyenService _taiNguyenService;
        private readonly IDatChoService _datChoService;
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            INguoiDungService nguoiDungService,
            ITaiNguyenService taiNguyenService,
            IDatChoService datChoService,
            ISystemSettingsService systemSettingsService,
            ILogger<AdminController> logger)
        {
            _nguoiDungService = nguoiDungService;
            _taiNguyenService = taiNguyenService;
            _datChoService = datChoService;
            _systemSettingsService = systemSettingsService;
            _logger = logger;
        }

        // Dashboard Statistics
        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var stats = new
                {
                    TongNguoiDung = await _nguoiDungService.DemTongNguoiDungAsync(),
                    TaiNguyenKhaDung = await _taiNguyenService.DemTaiNguyenKhaDungAsync(),
                    TyLeKhaDung = await _taiNguyenService.TinhTyLeKhaDungAsync(),
                    DatChoHomNay = await _datChoService.DemDatChoHomNayAsync(),
                    DatChoChoDuyet = await _datChoService.DemDatChoChoDuyetAsync(),
                    TyLeSuDung = await _datChoService.TinhTyLeSuDungAsync(),
                    // Thống kê bổ sung
                    TongTaiNguyen = await _taiNguyenService.DemTongTaiNguyenAsync(),
                    NguoiDungHoatDong = await _nguoiDungService.DemNguoiDungHoatDongAsync(),
                    TyLeDatChoThanhCong = await _datChoService.TinhTyLeDatChoThanhCongAsync(DateTime.Today.AddDays(-30), DateTime.Today)
                };

                return Ok(new { ThanhCong = true, DuLieu = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê dashboard");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // System Settings
        [HttpGet("settings")]
        public async Task<IActionResult> GetSystemSettings()
        {
            try
            {
                var result = await _systemSettingsService.LayTatCaSettingsAsync();
                if (!result.ThanhCong)
                {
                    return StatusCode(500, new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, DuLieu = result.DuLieu });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy cài đặt hệ thống");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpGet("settings/general")]
        public async Task<IActionResult> GetGeneralSettings()
        {
            try
            {
                var result = await _systemSettingsService.LayGeneralSettingsAsync();
                if (!result.ThanhCong)
                {
                    return StatusCode(500, new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, DuLieu = result.DuLieu });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy cài đặt chung");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpGet("settings/email")]
        public async Task<IActionResult> GetEmailSettings()
        {
            try
            {
                var result = await _systemSettingsService.LayEmailSettingsAsync();
                if (!result.ThanhCong)
                {
                    return StatusCode(500, new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, DuLieu = result.DuLieu });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy cài đặt email");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpGet("settings/booking")]
        public async Task<IActionResult> GetBookingSettings()
        {
            try
            {
                var result = await _systemSettingsService.LayBookingSettingsAsync();
                if (!result.ThanhCong)
                {
                    return StatusCode(500, new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, DuLieu = result.DuLieu });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy cài đặt đặt chỗ");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpGet("settings/security")]
        public async Task<IActionResult> GetSecuritySettings()
        {
            try
            {
                var result = await _systemSettingsService.LaySecuritySettingsAsync();
                if (!result.ThanhCong)
                {
                    return StatusCode(500, new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, DuLieu = result.DuLieu });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy cài đặt bảo mật");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("settings/general")]
        public async Task<IActionResult> UpdateGeneralSettings([FromBody] GeneralSettingsDTO settings)
        {
            try
            {
                var result = await _systemSettingsService.CapNhatGeneralSettingsAsync(settings);
                if (!result.ThanhCong)
                {
                    return BadRequest(new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, ThongBao = "Cập nhật cài đặt chung thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật cài đặt chung");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("settings/email")]
        public async Task<IActionResult> UpdateEmailSettings([FromBody] EmailSettingsDTO settings)
        {
            try
            {
                var result = await _systemSettingsService.CapNhatEmailSettingsAsync(settings);
                if (!result.ThanhCong)
                {
                    return BadRequest(new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, ThongBao = "Cập nhật cài đặt email thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật cài đặt email");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("settings/booking")]
        public async Task<IActionResult> UpdateBookingSettings([FromBody] BookingSettingsDTO settings)
        {
            try
            {
                var result = await _systemSettingsService.CapNhatBookingSettingsAsync(settings);
                if (!result.ThanhCong)
                {
                    return BadRequest(new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, ThongBao = "Cập nhật cài đặt đặt chỗ thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật cài đặt đặt chỗ");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("settings/security")]
        public async Task<IActionResult> UpdateSecuritySettings([FromBody] SecuritySettingsDTO settings)
        {
            try
            {
                var result = await _systemSettingsService.CapNhatSecuritySettingsAsync(settings);
                if (!result.ThanhCong)
                {
                    return BadRequest(new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, ThongBao = "Cập nhật cài đặt bảo mật thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật cài đặt bảo mật");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("settings/initialize")]
        public async Task<IActionResult> InitializeDefaultSettings()
        {
            try
            {
                var result = await _systemSettingsService.KhoiTaoSettingsMacDinhAsync();
                if (!result.ThanhCong)
                {
                    return BadRequest(new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, ThongBao = "Khởi tạo cài đặt mặc định thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi khởi tạo cài đặt mặc định");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("settings/reset")]
        public async Task<IActionResult> ResetDefaultSettings()
        {
            try
            {
                var result = await _systemSettingsService.ResetSettingsMacDinhAsync();
                if (!result.ThanhCong)
                {
                    return BadRequest(new { ThanhCong = false, ThongBao = result.ThongBao });
                }

                return Ok(new { ThanhCong = true, ThongBao = "Reset cài đặt về mặc định thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi reset cài đặt về mặc định");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // Resource Management
        [HttpGet("resources")]
        public async Task<IActionResult> GetResources([FromQuery] TaiNguyenSearchDTO searchDTO)
        {
            try
            {
                var result = await _taiNguyenService.LayDanhSachTaiNguyenAsync(searchDTO);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách tài nguyên");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("resources")]
        public async Task<IActionResult> CreateResource([FromBody] TaiNguyenCreateDTO createDTO)
        {
            try
            {
                var result = await _taiNguyenService.ThemTaiNguyenAsync(createDTO);
                if (!result.ThanhCong) return BadRequest(result);
                return CreatedAtAction(nameof(GetResources), result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo tài nguyên");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPut("resources/{id}")]
        public async Task<IActionResult> UpdateResource(int id, [FromBody] TaiNguyenUpdateDTO updateDTO)
        {
            try
            {
                var result = await _taiNguyenService.CapNhatTaiNguyenAsync(id, updateDTO);
                if (!result.ThanhCong) return BadRequest(result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật tài nguyên {Id}", id);
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpDelete("resources/{id}")]
        public async Task<IActionResult> DeleteResource(int id)
        {
            try
            {
                var result = await _taiNguyenService.XoaTaiNguyenAsync(id);
                if (!result.ThanhCong) return BadRequest(result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa tài nguyên {Id}", id);
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // Booking Management
        [HttpGet("bookings")]
        public async Task<IActionResult> GetBookings([FromQuery] DatChoSearchDTO searchDTO)
        {
            try
            {
                var result = await _datChoService.LayDanhSachDatChoAsync(searchDTO);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách đặt chỗ");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("bookings/{id}/approve")]
        public async Task<IActionResult> ApproveBooking(int id)
        {
            try
            {
                var result = await _datChoService.DuyetDatChoAsync(id);
                if (!result.ThanhCong) return BadRequest(result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi duyệt đặt chỗ {Id}", id);
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        [HttpPost("bookings/{id}/reject")]
        public async Task<IActionResult> RejectBooking(int id, [FromBody] TuChoiDatChoDTO dto)
        {
            try
            {
                var result = await _datChoService.TuChoiDatChoAsync(id, dto);
                if (!result.ThanhCong) return BadRequest(result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi từ chối đặt chỗ {Id}", id);
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // Statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Today.AddDays(-30);
                var to = toDate ?? DateTime.Today;

                var stats = new
                {
                    UserStats = await _nguoiDungService.LayThongKeNguoiDungAsync(),
                    ResourceStats = await _taiNguyenService.LayThongKeTaiNguyenAsync(0), // Giả sử 0 là để lấy thống kê cho tất cả tài nguyên
                    BookingStats = await _datChoService.LayThongKeDatChoAsync(from, to)
                };

                return Ok(new { ThanhCong = true, DuLieu = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // Thống kê chi tiết theo loại tài nguyên
        [HttpGet("statistics/resources-by-category")]
        public async Task<IActionResult> GetResourceStatisticsByCategory()
        {
            try
            {
                var loaiTaiNguyens = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
                var stats = new List<object>();

                foreach (var loai in loaiTaiNguyens.DuLieu ?? new List<LoaiTaiNguyenDTO>())
                {
                    var soLuong = await _taiNguyenService.DemTaiNguyenTheoLoaiAsync(loai.LoaiTaiNguyenId);
                    stats.Add(new
                    {
                        LoaiTaiNguyenId = loai.LoaiTaiNguyenId,
                        TenLoai = loai.TenLoai,
                        SoLuong = soLuong,
                        Icon = loai.Icon
                    });
                }

                return Ok(new { ThanhCong = true, DuLieu = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê tài nguyên theo loại");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // Thống kê đặt chỗ theo ngày
        [HttpGet("statistics/bookings-by-date")]
        public async Task<IActionResult> GetBookingStatisticsByDate([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Today.AddDays(-30);
                var to = toDate ?? DateTime.Today;

                var stats = await _datChoService.LayThongKeDatChoTheoNgayAsync(from, to);

                return Ok(new { ThanhCong = true, DuLieu = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê đặt chỗ theo ngày");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }

        // Thống kê người dùng mới
        [HttpGet("statistics/new-users")]
        public async Task<IActionResult> GetNewUserStatistics([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Today.AddDays(-30);
                var to = toDate ?? DateTime.Today;

                var soLuongNguoiDungMoi = await _nguoiDungService.DemNguoiDungMoiAsync(from, to);

                return Ok(new { ThanhCong = true, DuLieu = new { SoLuongNguoiDungMoi = soLuongNguoiDungMoi, TuNgay = from, DenNgay = to } });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê người dùng mới");
                return StatusCode(500, new { ThanhCong = false, ThongBao = "Lỗi server" });
            }
        }
    }
}