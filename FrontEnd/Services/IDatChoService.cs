using DNUResourceBooker.Web.Models;

namespace DNUResourceBooker.Web.Services
{
    public interface IDatChoService
    {
        Task<List<DatChoModel>> LayDanhSachDatChoAsync();
        Task<List<DatChoModel>> LayDatChoGanDayAsync();
        Task<DatChoModel?> LayDatChoTheoIdAsync(int id);
        Task<bool> TaoDatChoAsync(DatChoCreateModel model);
        Task<bool> HuyDatChoAsync(int id);
        Task<List<DatChoModel>> LayLichSuDatChoAsync();
        Task<List<DatChoModel>> LayTatCaDatChoAsync(int page, string? trangThai);
        Task<bool> DuyetDatChoAsync(int id, int nguoiDungId, string trangThai, string? lyDoTuChoi);
        Task<List<dynamic>> LayLichKhaDungAsync(int taiNguyenId, DateTime ngay);
        Task<List<dynamic>> LayLichThangAsync(int taiNguyenId, int thang, int nam);
    }
} 