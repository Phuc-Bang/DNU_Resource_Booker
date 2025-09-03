using DNUResourceBooker.API.DTOs;

namespace DNUResourceBooker.API.Services
{
    public interface ILichTaiNguyenService
    {
        Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayDanhSachLichDatAsync(LichTaiNguyenSearchDTO searchDTO);
        Task<ServiceResponse<LichTaiNguyenDTO>> LayLichDatTheoIdAsync(int lichTaiNguyenId);
        Task<ServiceResponse<LichTaiNguyenDTO>> DatChoAsync(int nguoiDungId, LichTaiNguyenCreateDTO createDTO);
        Task<ServiceResponse<LichTaiNguyenDTO>> CapNhatLichDatAsync(int lichTaiNguyenId, LichTaiNguyenUpdateDTO updateDTO);
        Task<ServiceResponse<bool>> HuyLichDatAsync(int lichTaiNguyenId, int nguoiDungId);
        Task<ServiceResponse<bool>> DuyetLichDatAsync(int lichTaiNguyenId, int adminId, LichTaiNguyenDuyetDTO duyetDTO);
        Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayLichKhaDungAsync(LichTaiNguyenKhaDungDTO khaDungDTO);
        Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayDatChoGanDayAsync(int nguoiDungId);
    }
} 