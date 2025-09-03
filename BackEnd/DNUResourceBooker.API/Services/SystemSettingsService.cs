using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace DNUResourceBooker.API.Services
{
    public class SystemSettingsService : ISystemSettingsService
    {
        private readonly DNUContext _context;
        private readonly ILogger<SystemSettingsService> _logger;

        public SystemSettingsService(DNUContext context, ILogger<SystemSettingsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ServiceResponse<AllSettingsDTO>> LayTatCaSettingsAsync()
        {
            try
            {
                var generalSettings = await LayGeneralSettingsAsync();
                var emailSettings = await LayEmailSettingsAsync();
                var bookingSettings = await LayBookingSettingsAsync();
                var securitySettings = await LaySecuritySettingsAsync();

                var allSettings = new AllSettingsDTO
                {
                    General = generalSettings.DuLieu ?? new GeneralSettingsDTO(),
                    Email = emailSettings.DuLieu ?? new EmailSettingsDTO(),
                    Booking = bookingSettings.DuLieu ?? new BookingSettingsDTO(),
                    Security = securitySettings.DuLieu ?? new SecuritySettingsDTO()
                };

                return ServiceResponse<AllSettingsDTO>.ThanhCongResponse(allSettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy tất cả settings");
                return ServiceResponse<AllSettingsDTO>.LoiResponse($"Lỗi khi lấy settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GeneralSettingsDTO>> LayGeneralSettingsAsync()
        {
            try
            {
                var settings = await _context.SystemSettings
                    .Where(s => s.Category == "General")
                    .ToListAsync();

                var generalSettings = new GeneralSettingsDTO();

                foreach (var setting in settings)
                {
                    switch (setting.Key)
                    {
                        case "SystemName":
                            generalSettings.SystemName = setting.Value;
                            break;
                        case "Version":
                            generalSettings.Version = setting.Value;
                            break;
                        case "Description":
                            generalSettings.Description = setting.Value;
                            break;
                        case "TimeZone":
                            generalSettings.TimeZone = setting.Value;
                            break;
                        case "Language":
                            generalSettings.Language = setting.Value;
                            break;
                        case "MaintenanceMode":
                            generalSettings.MaintenanceMode = bool.Parse(setting.Value);
                            break;
                    }
                }

                return ServiceResponse<GeneralSettingsDTO>.ThanhCongResponse(generalSettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy general settings");
                return ServiceResponse<GeneralSettingsDTO>.LoiResponse($"Lỗi khi lấy general settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<EmailSettingsDTO>> LayEmailSettingsAsync()
        {
            try
            {
                var settings = await _context.SystemSettings
                    .Where(s => s.Category == "Email")
                    .ToListAsync();

                var emailSettings = new EmailSettingsDTO();

                foreach (var setting in settings)
                {
                    switch (setting.Key)
                    {
                        case "SmtpServer":
                            emailSettings.SmtpServer = setting.Value;
                            break;
                        case "SmtpPort":
                            emailSettings.SmtpPort = int.Parse(setting.Value);
                            break;
                        case "EmailFrom":
                            emailSettings.EmailFrom = setting.Value;
                            break;
                        case "EmailDisplayName":
                            emailSettings.EmailDisplayName = setting.Value;
                            break;
                        case "EnableSSL":
                            emailSettings.EnableSSL = bool.Parse(setting.Value);
                            break;
                        case "EnableNotifications":
                            emailSettings.EnableNotifications = bool.Parse(setting.Value);
                            break;
                    }
                }

                return ServiceResponse<EmailSettingsDTO>.ThanhCongResponse(emailSettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy email settings");
                return ServiceResponse<EmailSettingsDTO>.LoiResponse($"Lỗi khi lấy email settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<BookingSettingsDTO>> LayBookingSettingsAsync()
        {
            try
            {
                var settings = await _context.SystemSettings
                    .Where(s => s.Category == "Booking")
                    .ToListAsync();

                var bookingSettings = new BookingSettingsDTO();

                foreach (var setting in settings)
                {
                    switch (setting.Key)
                    {
                        case "MinBookingAdvance":
                            bookingSettings.MinBookingAdvance = int.Parse(setting.Value);
                            break;
                        case "MaxBookingAdvance":
                            bookingSettings.MaxBookingAdvance = int.Parse(setting.Value);
                            break;
                        case "MinUsageTime":
                            bookingSettings.MinUsageTime = int.Parse(setting.Value);
                            break;
                        case "MaxUsageTime":
                            bookingSettings.MaxUsageTime = int.Parse(setting.Value);
                            break;
                        case "OpeningTime":
                            bookingSettings.OpeningTime = setting.Value;
                            break;
                        case "ClosingTime":
                            bookingSettings.ClosingTime = setting.Value;
                            break;
                        case "AutoApprove":
                            bookingSettings.AutoApprove = bool.Parse(setting.Value);
                            break;
                        case "AllowOverlap":
                            bookingSettings.AllowOverlap = bool.Parse(setting.Value);
                            break;
                    }
                }

                return ServiceResponse<BookingSettingsDTO>.ThanhCongResponse(bookingSettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy booking settings");
                return ServiceResponse<BookingSettingsDTO>.LoiResponse($"Lỗi khi lấy booking settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<SecuritySettingsDTO>> LaySecuritySettingsAsync()
        {
            try
            {
                var settings = await _context.SystemSettings
                    .Where(s => s.Category == "Security")
                    .ToListAsync();

                var securitySettings = new SecuritySettingsDTO();

                foreach (var setting in settings)
                {
                    switch (setting.Key)
                    {
                        case "MinPasswordLength":
                            securitySettings.MinPasswordLength = int.Parse(setting.Value);
                            break;
                        case "SessionTimeout":
                            securitySettings.SessionTimeout = int.Parse(setting.Value);
                            break;
                        case "MaxLoginAttempts":
                            securitySettings.MaxLoginAttempts = int.Parse(setting.Value);
                            break;
                        case "LockoutDuration":
                            securitySettings.LockoutDuration = int.Parse(setting.Value);
                            break;
                        case "Require2FA":
                            securitySettings.Require2FA = bool.Parse(setting.Value);
                            break;
                        case "LogLoginAttempts":
                            securitySettings.LogLoginAttempts = bool.Parse(setting.Value);
                            break;
                        case "EnableCaptcha":
                            securitySettings.EnableCaptcha = bool.Parse(setting.Value);
                            break;
                    }
                }

                return ServiceResponse<SecuritySettingsDTO>.ThanhCongResponse(securitySettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy security settings");
                return ServiceResponse<SecuritySettingsDTO>.LoiResponse($"Lỗi khi lấy security settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<string>> LaySettingAsync(string key)
        {
            try
            {
                var setting = await _context.SystemSettings
                    .FirstOrDefaultAsync(s => s.Key == key);

                if (setting == null)
                {
                    return ServiceResponse<string>.LoiResponse($"Không tìm thấy setting với key: {key}");
                }

                return ServiceResponse<string>.ThanhCongResponse(setting.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy setting {Key}", key);
                return ServiceResponse<string>.LoiResponse($"Lỗi khi lấy setting: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> CapNhatGeneralSettingsAsync(GeneralSettingsDTO settings)
        {
            try
            {
                var updates = new List<SystemSettingsUpdateDTO>
                {
                    new() { Key = "SystemName", Value = settings.SystemName, Category = "General" },
                    new() { Key = "Version", Value = settings.Version, Category = "General" },
                    new() { Key = "Description", Value = settings.Description, Category = "General" },
                    new() { Key = "TimeZone", Value = settings.TimeZone, Category = "General" },
                    new() { Key = "Language", Value = settings.Language, Category = "General" },
                    new() { Key = "MaintenanceMode", Value = settings.MaintenanceMode.ToString(), Category = "General" }
                };

                return await CapNhatNhieuSettingsAsync(new SystemSettingsBulkUpdateDTO { Settings = updates });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật general settings");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi cập nhật general settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> CapNhatEmailSettingsAsync(EmailSettingsDTO settings)
        {
            try
            {
                var updates = new List<SystemSettingsUpdateDTO>
                {
                    new() { Key = "SmtpServer", Value = settings.SmtpServer, Category = "Email" },
                    new() { Key = "SmtpPort", Value = settings.SmtpPort.ToString(), Category = "Email" },
                    new() { Key = "EmailFrom", Value = settings.EmailFrom, Category = "Email" },
                    new() { Key = "EmailDisplayName", Value = settings.EmailDisplayName, Category = "Email" },
                    new() { Key = "EnableSSL", Value = settings.EnableSSL.ToString(), Category = "Email" },
                    new() { Key = "EnableNotifications", Value = settings.EnableNotifications.ToString(), Category = "Email" }
                };

                return await CapNhatNhieuSettingsAsync(new SystemSettingsBulkUpdateDTO { Settings = updates });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật email settings");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi cập nhật email settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> CapNhatBookingSettingsAsync(BookingSettingsDTO settings)
        {
            try
            {
                var updates = new List<SystemSettingsUpdateDTO>
                {
                    new() { Key = "MinBookingAdvance", Value = settings.MinBookingAdvance.ToString(), Category = "Booking" },
                    new() { Key = "MaxBookingAdvance", Value = settings.MaxBookingAdvance.ToString(), Category = "Booking" },
                    new() { Key = "MinUsageTime", Value = settings.MinUsageTime.ToString(), Category = "Booking" },
                    new() { Key = "MaxUsageTime", Value = settings.MaxUsageTime.ToString(), Category = "Booking" },
                    new() { Key = "OpeningTime", Value = settings.OpeningTime, Category = "Booking" },
                    new() { Key = "ClosingTime", Value = settings.ClosingTime, Category = "Booking" },
                    new() { Key = "AutoApprove", Value = settings.AutoApprove.ToString(), Category = "Booking" },
                    new() { Key = "AllowOverlap", Value = settings.AllowOverlap.ToString(), Category = "Booking" }
                };

                return await CapNhatNhieuSettingsAsync(new SystemSettingsBulkUpdateDTO { Settings = updates });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật booking settings");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi cập nhật booking settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> CapNhatSecuritySettingsAsync(SecuritySettingsDTO settings)
        {
            try
            {
                var updates = new List<SystemSettingsUpdateDTO>
                {
                    new() { Key = "MinPasswordLength", Value = settings.MinPasswordLength.ToString(), Category = "Security" },
                    new() { Key = "SessionTimeout", Value = settings.SessionTimeout.ToString(), Category = "Security" },
                    new() { Key = "MaxLoginAttempts", Value = settings.MaxLoginAttempts.ToString(), Category = "Security" },
                    new() { Key = "LockoutDuration", Value = settings.LockoutDuration.ToString(), Category = "Security" },
                    new() { Key = "Require2FA", Value = settings.Require2FA.ToString(), Category = "Security" },
                    new() { Key = "LogLoginAttempts", Value = settings.LogLoginAttempts.ToString(), Category = "Security" },
                    new() { Key = "EnableCaptcha", Value = settings.EnableCaptcha.ToString(), Category = "Security" }
                };

                return await CapNhatNhieuSettingsAsync(new SystemSettingsBulkUpdateDTO { Settings = updates });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật security settings");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi cập nhật security settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> CapNhatSettingAsync(string key, string value, string? nguoiCapNhat = null)
        {
            try
            {
                var setting = await _context.SystemSettings
                    .FirstOrDefaultAsync(s => s.Key == key);

                if (setting == null)
                {
                    return ServiceResponse<bool>.LoiResponse($"Không tìm thấy setting với key: {key}");
                }

                setting.Value = value;
                setting.NgayCapNhat = DateTime.Now;
                setting.NguoiCapNhat = nguoiCapNhat;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Đã cập nhật setting {Key} = {Value} bởi {NguoiCapNhat}", key, value, nguoiCapNhat);

                return ServiceResponse<bool>.ThanhCongResponse(true, "Cập nhật setting thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật setting {Key}", key);
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi cập nhật setting: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> CapNhatNhieuSettingsAsync(SystemSettingsBulkUpdateDTO settings, string? nguoiCapNhat = null)
        {
            try
            {
                foreach (var settingUpdate in settings.Settings)
                {
                    var existingSetting = await _context.SystemSettings
                        .FirstOrDefaultAsync(s => s.Key == settingUpdate.Key);

                    if (existingSetting != null)
                    {
                        existingSetting.Value = settingUpdate.Value;
                        existingSetting.Description = settingUpdate.Description;
                        existingSetting.Category = settingUpdate.Category;
                        existingSetting.NgayCapNhat = DateTime.Now;
                        existingSetting.NguoiCapNhat = nguoiCapNhat;
                    }
                    else
                    {
                        var newSetting = new SystemSettings
                        {
                            Key = settingUpdate.Key,
                            Value = settingUpdate.Value,
                            Description = settingUpdate.Description,
                            Category = settingUpdate.Category,
                            NgayTao = DateTime.Now,
                            NguoiCapNhat = nguoiCapNhat
                        };
                        _context.SystemSettings.Add(newSetting);
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Đã cập nhật {Count} settings bởi {NguoiCapNhat}", settings.Settings.Count, nguoiCapNhat);

                return ServiceResponse<bool>.ThanhCongResponse(true, "Cập nhật settings thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật nhiều settings");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi cập nhật settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> KhoiTaoSettingsMacDinhAsync()
        {
            try
            {
                var defaultSettings = new List<SystemSettings>
                {
                    // General Settings
                    new() { Key = "SystemName", Value = "DNU Resource Booker", Category = "General", Description = "Tên hệ thống" },
                    new() { Key = "Version", Value = "v1.0.0", Category = "General", Description = "Phiên bản hệ thống" },
                    new() { Key = "Description", Value = "Hệ thống đặt tài nguyên trực tuyến cho sinh viên và giảng viên Đại học Đại Nam", Category = "General", Description = "Mô tả hệ thống" },
                    new() { Key = "TimeZone", Value = "Asia/Ho_Chi_Minh", Category = "General", Description = "Múi giờ hệ thống" },
                    new() { Key = "Language", Value = "vi", Category = "General", Description = "Ngôn ngữ mặc định" },
                    new() { Key = "MaintenanceMode", Value = "false", Category = "General", Description = "Chế độ bảo trì" },

                    // Email Settings
                    new() { Key = "SmtpServer", Value = "smtp.gmail.com", Category = "Email", Description = "SMTP Server" },
                    new() { Key = "SmtpPort", Value = "587", Category = "Email", Description = "SMTP Port" },
                    new() { Key = "EmailFrom", Value = "booker@dainam.edu.vn", Category = "Email", Description = "Email gửi đi" },
                    new() { Key = "EmailDisplayName", Value = "DNU Resource Booker", Category = "Email", Description = "Tên hiển thị email" },
                    new() { Key = "EnableSSL", Value = "true", Category = "Email", Description = "Bật SSL" },
                    new() { Key = "EnableNotifications", Value = "true", Category = "Email", Description = "Bật thông báo email" },

                    // Booking Settings
                    new() { Key = "MinBookingAdvance", Value = "2", Category = "Booking", Description = "Thời gian đặt trước tối thiểu (ngày)" },
                    new() { Key = "MaxBookingAdvance", Value = "30", Category = "Booking", Description = "Thời gian đặt trước tối đa (ngày)" },
                    new() { Key = "MinUsageTime", Value = "30", Category = "Booking", Description = "Thời gian sử dụng tối thiểu (phút)" },
                    new() { Key = "MaxUsageTime", Value = "8", Category = "Booking", Description = "Thời gian sử dụng tối đa (giờ)" },
                    new() { Key = "OpeningTime", Value = "07:00", Category = "Booking", Description = "Giờ mở cửa" },
                    new() { Key = "ClosingTime", Value = "22:00", Category = "Booking", Description = "Giờ đóng cửa" },
                    new() { Key = "AutoApprove", Value = "false", Category = "Booking", Description = "Tự động duyệt đặt chỗ" },
                    new() { Key = "AllowOverlap", Value = "false", Category = "Booking", Description = "Cho phép đặt chỗ trùng lịch" },

                    // Security Settings
                    new() { Key = "MinPasswordLength", Value = "8", Category = "Security", Description = "Độ dài mật khẩu tối thiểu" },
                    new() { Key = "SessionTimeout", Value = "30", Category = "Security", Description = "Thời gian hết hạn session (phút)" },
                    new() { Key = "MaxLoginAttempts", Value = "5", Category = "Security", Description = "Số lần đăng nhập sai tối đa" },
                    new() { Key = "LockoutDuration", Value = "15", Category = "Security", Description = "Thời gian khóa tài khoản (phút)" },
                    new() { Key = "Require2FA", Value = "false", Category = "Security", Description = "Yêu cầu xác thực 2 lớp" },
                    new() { Key = "LogLoginAttempts", Value = "true", Category = "Security", Description = "Ghi log đăng nhập" },
                    new() { Key = "EnableCaptcha", Value = "true", Category = "Security", Description = "Bật CAPTCHA" }
                };

                foreach (var setting in defaultSettings)
                {
                    var existingSetting = await _context.SystemSettings
                        .FirstOrDefaultAsync(s => s.Key == setting.Key);

                    if (existingSetting == null)
                    {
                        setting.NgayTao = DateTime.Now;
                        _context.SystemSettings.Add(setting);
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Đã khởi tạo settings mặc định");

                return ServiceResponse<bool>.ThanhCongResponse(true, "Khởi tạo settings mặc định thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi khởi tạo settings mặc định");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi khởi tạo settings mặc định: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> ResetSettingsMacDinhAsync()
        {
            try
            {
                // Xóa tất cả settings hiện tại
                var existingSettings = await _context.SystemSettings.ToListAsync();
                _context.SystemSettings.RemoveRange(existingSettings);

                // Khởi tạo lại settings mặc định
                var result = await KhoiTaoSettingsMacDinhAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi reset settings về mặc định");
                return ServiceResponse<bool>.LoiResponse($"Lỗi khi reset settings: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<List<SystemSettingsDTO>>> LayLichSuThayDoiAsync(string? key = null)
        {
            try
            {
                var query = _context.SystemSettings.AsQueryable();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(s => s.Key == key);
                }

                var settings = await query
                    .OrderByDescending(s => s.NgayCapNhat ?? s.NgayTao)
                    .Select(s => new SystemSettingsDTO
                    {
                        Id = s.Id,
                        Key = s.Key,
                        Value = s.Value,
                        Description = s.Description,
                        Category = s.Category,
                        NgayTao = s.NgayTao,
                        NgayCapNhat = s.NgayCapNhat,
                        NguoiCapNhat = s.NguoiCapNhat
                    })
                    .ToListAsync();

                return ServiceResponse<List<SystemSettingsDTO>>.ThanhCongResponse(settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy lịch sử thay đổi settings");
                return ServiceResponse<List<SystemSettingsDTO>>.LoiResponse($"Lỗi khi lấy lịch sử: {ex.Message}");
            }
        }
    }
}
