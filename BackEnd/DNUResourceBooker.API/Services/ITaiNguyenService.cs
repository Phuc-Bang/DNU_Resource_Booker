using DNUResourceBooker.API.DTOs;

namespace DNUResourceBooker.API.Services
{
    public interface ITaiNguyenService
    {
        Task<ServiceResponse<List<TaiNguyenDTO>>> LayDanhSachTaiNguyenAsync(TaiNguyenSearchDTO searchDTO);
        Task<ServiceResponse<TaiNguyenDTO>> LayTaiNguyenTheoIdAsync(int taiNguyenId);
        Task<ServiceResponse<TaiNguyenDTO>> LayTaiNguyenChiTietAsync(int taiNguyenId); // Method mới
        Task<ServiceResponse<TaiNguyenDTO>> ThemTaiNguyenAsync(TaiNguyenCreateDTO createDTO);
        Task<ServiceResponse<TaiNguyenDTO>> CapNhatTaiNguyenAsync(int taiNguyenId, TaiNguyenUpdateDTO updateDTO);
        Task<ServiceResponse<bool>> XoaTaiNguyenAsync(int taiNguyenId);
        Task<ServiceResponse<List<LoaiTaiNguyenDTO>>> LayDanhSachLoaiTaiNguyenAsync();
        Task<ServiceResponse<List<TaiNguyenDTO>>> LayTaiNguyenPhoBienAsync();
        Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayLichSuDatChoAsync(int taiNguyenId, DateTime? tuNgay, DateTime? denNgay); // Method mới
        Task<ServiceResponse<Dictionary<string, object>>> LayThongKeTaiNguyenAsync(int taiNguyenId); // Method mới
        Task<ServiceResponse<List<dynamic>>> LayLichDatCuaTaiNguyenAsync(int taiNguyenId); // Method mới
        
        // Thống kê tổng quan
        Task<int> DemTongTaiNguyenAsync();
        Task<int> DemTaiNguyenKhaDungAsync();
        Task<double> TinhTyLeKhaDungAsync();
        Task<int> DemTaiNguyenTheoLoaiAsync(int loaiTaiNguyenId);
    }
} 