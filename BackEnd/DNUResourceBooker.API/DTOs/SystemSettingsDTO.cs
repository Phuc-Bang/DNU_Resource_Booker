using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class SystemSettingsDTO
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public string? NguoiCapNhat { get; set; }
    }

    public class SystemSettingsUpdateDTO
    {
        [Required]
        public string Key { get; set; } = string.Empty;
        
        [Required]
        public string Value { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        public string? Category { get; set; }
    }

    public class SystemSettingsBulkUpdateDTO
    {
        public List<SystemSettingsUpdateDTO> Settings { get; set; } = new List<SystemSettingsUpdateDTO>();
    }

    // DTO cho các cài đặt cụ thể
    public class GeneralSettingsDTO
    {
        public string SystemName { get; set; } = "DNU Resource Booker";
        public string Version { get; set; } = "v1.0.0";
        public string Description { get; set; } = "Hệ thống đặt tài nguyên trực tuyến cho sinh viên và giảng viên Đại học Đại Nam";
        public string TimeZone { get; set; } = "Asia/Ho_Chi_Minh";
        public string Language { get; set; } = "vi";
        public bool MaintenanceMode { get; set; } = false;
    }

    public class EmailSettingsDTO
    {
        public string SmtpServer { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public string EmailFrom { get; set; } = "booker@dainam.edu.vn";
        public string EmailDisplayName { get; set; } = "DNU Resource Booker";
        public bool EnableSSL { get; set; } = true;
        public bool EnableNotifications { get; set; } = true;
    }

    public class BookingSettingsDTO
    {
        public int MinBookingAdvance { get; set; } = 2; // ngày
        public int MaxBookingAdvance { get; set; } = 30; // ngày
        public int MinUsageTime { get; set; } = 30; // phút
        public int MaxUsageTime { get; set; } = 8; // giờ
        public string OpeningTime { get; set; } = "07:00";
        public string ClosingTime { get; set; } = "22:00";
        public bool AutoApprove { get; set; } = false;
        public bool AllowOverlap { get; set; } = false;
    }

    public class SecuritySettingsDTO
    {
        public int MinPasswordLength { get; set; } = 8;
        public int SessionTimeout { get; set; } = 30; // phút
        public int MaxLoginAttempts { get; set; } = 5;
        public int LockoutDuration { get; set; } = 15; // phút
        public bool Require2FA { get; set; } = false;
        public bool LogLoginAttempts { get; set; } = true;
        public bool EnableCaptcha { get; set; } = true;
    }

    public class AllSettingsDTO
    {
        public GeneralSettingsDTO General { get; set; } = new GeneralSettingsDTO();
        public EmailSettingsDTO Email { get; set; } = new EmailSettingsDTO();
        public BookingSettingsDTO Booking { get; set; } = new BookingSettingsDTO();
        public SecuritySettingsDTO Security { get; set; } = new SecuritySettingsDTO();
    }
}
