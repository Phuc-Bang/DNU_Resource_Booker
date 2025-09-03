using DNUResourceBooker.Web.Models;

namespace DNUResourceBooker.Web.Services
{
    public interface ITaiNguyenService
    {
        Task<List<TaiNguyenModel>> LayDanhSachTaiNguyenAsync();
        Task<TaiNguyenModel?> LayTaiNguyenTheoIdAsync(int id);
        Task<TaiNguyenModel?> LayTaiNguyenChiTietAsync(int id); // Method mới để lấy thông tin chi tiết
        Task<List<TaiNguyenModel>> TimKiemTaiNguyenAsync(TaiNguyenSearchModel searchModel);
        Task<List<TaiNguyenModel>> LayTaiNguyenPhoBienAsync();
        Task<bool> KiemTraTaiNguyenKhaDungAsync(int taiNguyenId, DateTime ngay, TimeSpan batDau, TimeSpan ketThuc);
        Task<List<dynamic>> LayDanhSachLoaiTaiNguyenAsync();
        Task<List<dynamic>> LayLichDatCuaTaiNguyenAsync(int taiNguyenId);
        Task<List<LichTaiNguyenModel>> LayLichSuDatChoAsync(int taiNguyenId, DateTime? tuNgay = null, DateTime? denNgay = null); // Method mới
        Task<Dictionary<string, object>> LayThongKeTaiNguyenAsync(int taiNguyenId); // Method mới
        Task<List<TaiNguyenModel>> LayTatCaTaiNguyenAsync();
        Task<bool> ThemTaiNguyenAsync(TaiNguyenCreateModel model);
        Task<bool> CapNhatTaiNguyenAsync(int id, TaiNguyenUpdateModel model);
        Task<bool> XoaTaiNguyenAsync(int id);
    }
} 