using DNUResourceBooker.API.DTOs;

namespace DNUResourceBooker.API.Services
{
    public interface IDatChoService
    {
        Task<int> DemDatChoHomNayAsync();
        Task<int> DemDatChoChoDuyetAsync();
        Task<double> TinhTyLeSuDungAsync();
        Task<ServiceResponse<List<DatChoDTO>>> LayDanhSachDatChoAsync(DatChoSearchDTO searchDTO);
        Task<ServiceResponse<DatChoDTO>> DuyetDatChoAsync(int datChoId);
        Task<ServiceResponse<DatChoDTO>> TuChoiDatChoAsync(int datChoId, TuChoiDatChoDTO dto);
        Task<ServiceResponse<object>> LayThongKeDatChoAsync(DateTime fromDate, DateTime toDate);
        
        // Thống kê bổ sung
        Task<int> DemDatChoTheoTrangThaiAsync(string trangThai);
        Task<double> TinhTyLeDatChoThanhCongAsync(DateTime tuNgay, DateTime denNgay);
        Task<Dictionary<string, int>> LayThongKeDatChoTheoNgayAsync(DateTime tuNgay, DateTime denNgay);
    }
} 