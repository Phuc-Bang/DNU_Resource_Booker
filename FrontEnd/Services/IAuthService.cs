using DNUResourceBooker.Web.Models;

namespace DNUResourceBooker.Web.Services
{
    public interface IAuthService
    {
        Task<bool> DangNhapAsync(LoginModel model);
        Task<bool> DangKyAsync(RegisterModel model);
        Task<bool> DangXuatAsync();
        Task<bool> QuenMatKhauAsync(string email);
        Task<bool> DoiMatKhauAsync(DoiMatKhauModel model);
        Task<NguoiDungModel?> LayThongTinNguoiDungAsync();
        bool KiemTraDangNhap();
        string? LayToken();
    }
} 