using DNUResourceBooker.API.DTOs;

namespace DNUResourceBooker.API.Services
{
    public interface ISystemSettingsService
    {
        // Lấy tất cả settings
        Task<ServiceResponse<AllSettingsDTO>> LayTatCaSettingsAsync();
        
        // Lấy settings theo category
        Task<ServiceResponse<GeneralSettingsDTO>> LayGeneralSettingsAsync();
        Task<ServiceResponse<EmailSettingsDTO>> LayEmailSettingsAsync();
        Task<ServiceResponse<BookingSettingsDTO>> LayBookingSettingsAsync();
        Task<ServiceResponse<SecuritySettingsDTO>> LaySecuritySettingsAsync();
        
        // Lấy setting theo key
        Task<ServiceResponse<string>> LaySettingAsync(string key);
        
        // Cập nhật settings
        Task<ServiceResponse<bool>> CapNhatGeneralSettingsAsync(GeneralSettingsDTO settings);
        Task<ServiceResponse<bool>> CapNhatEmailSettingsAsync(EmailSettingsDTO settings);
        Task<ServiceResponse<bool>> CapNhatBookingSettingsAsync(BookingSettingsDTO settings);
        Task<ServiceResponse<bool>> CapNhatSecuritySettingsAsync(SecuritySettingsDTO settings);
        
        // Cập nhật setting đơn lẻ
        Task<ServiceResponse<bool>> CapNhatSettingAsync(string key, string value, string? nguoiCapNhat = null);
        
        // Cập nhật nhiều settings cùng lúc
        Task<ServiceResponse<bool>> CapNhatNhieuSettingsAsync(SystemSettingsBulkUpdateDTO settings, string? nguoiCapNhat = null);
        
        // Khởi tạo settings mặc định
        Task<ServiceResponse<bool>> KhoiTaoSettingsMacDinhAsync();
        
        // Reset settings về mặc định
        Task<ServiceResponse<bool>> ResetSettingsMacDinhAsync();
        
        // Lấy lịch sử thay đổi settings
        Task<ServiceResponse<List<SystemSettingsDTO>>> LayLichSuThayDoiAsync(string? key = null);
    }
}
