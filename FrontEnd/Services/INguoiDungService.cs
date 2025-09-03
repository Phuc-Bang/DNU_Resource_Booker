using DNUResourceBooker.Web.Models;

namespace DNUResourceBooker.Web.Services
{
    public interface INguoiDungService
    {
        Task<NguoiDungModel?> LayThongTinNguoiDungAsync();
        Task<bool> CapNhatThongTinAsync(NguoiDungModel model);
        Task<bool> DoiMatKhauAsync(DoiMatKhauModel model);
        Task<bool> DoiMatKhauAsync(string nguoiDungId, DoiMatKhauModel model);
        Task<List<dynamic>> LayLichSuHoatDongAsync(string nguoiDungId);
        Task<bool> GuiEmailXacThucAsync(string nguoiDungId);
        Task<bool> XacThucEmailAsync(string nguoiDungId, string token);
        Task<bool> GuiEmailQuenMatKhauAsync(string email);
        Task<bool> DatLaiMatKhauAsync(string email, string token, string matKhauMoi);

        // Admin User Management methods
        Task<dynamic?> LayDanhSachNguoiDungAsync(int page = 1, int pageSize = 10, string? searchTerm = null, int? vaiTroId = null, bool? trangThaiHoatDong = null);
        Task<NguoiDungModel?> TaoNguoiDungAsync(NguoiDungModel model);
        Task<NguoiDungModel?> CapNhatNguoiDungAsync(int nguoiDungId, NguoiDungModel model);
        Task<bool> XoaNguoiDungAsync(int nguoiDungId);
        Task<bool> KhoaNguoiDungAsync(int nguoiDungId);
        Task<bool> MoKhoaNguoiDungAsync(int nguoiDungId);
        Task<bool> DatLaiMatKhauNguoiDungAsync(int nguoiDungId, string matKhauMoi);
        Task<dynamic?> LayThongKeNguoiDungAsync();
        Task<List<dynamic>> LayDanhSachVaiTroAsync();
    }
} 