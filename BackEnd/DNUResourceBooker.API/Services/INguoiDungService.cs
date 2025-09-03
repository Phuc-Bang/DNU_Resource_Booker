using DNUResourceBooker.API.DTOs;

namespace DNUResourceBooker.API.Services
{
    public interface INguoiDungService
    {
        Task<ServiceResponse<string>> DangKyAsync(RegisterDTO registerDTO);
        Task<ServiceResponse<string>> DangNhapAsync(LoginDTO loginDTO);
        Task<ServiceResponse<NguoiDungDTO>> LayThongTinNguoiDungAsync(int nguoiDungId);
        Task<ServiceResponse<NguoiDungDTO>> CapNhatThongTinAsync(int nguoiDungId, NguoiDungUpdateDTO updateDTO);
        Task<ServiceResponse<bool>> DoiMatKhauAsync(int nguoiDungId, DoiMatKhauDTO doiMatKhauDTO);
        Task<ServiceResponse<bool>> GuiEmailXacThucAsync(string email);
        Task<ServiceResponse<bool>> XacThucEmailAsync(string email, string maXacThuc);
        Task<ServiceResponse<bool>> GuiEmailQuenMatKhauAsync(string email);
        Task<ServiceResponse<bool>> DatLaiMatKhauAsync(string email, string maXacThuc, string matKhauMoi);

        // Admin User Management methods
        Task<ServiceResponse<NguoiDungListDTO>> LayDanhSachNguoiDungAsync(NguoiDungSearchDTO searchDTO);
        Task<ServiceResponse<NguoiDungDTO>> TaoNguoiDungAsync(NguoiDungCreateDTO createDTO);
        Task<ServiceResponse<NguoiDungDTO>> CapNhatNguoiDungAsync(int nguoiDungId, NguoiDungAdminUpdateDTO updateDTO);
        Task<ServiceResponse<bool>> XoaNguoiDungAsync(int nguoiDungId);
        Task<ServiceResponse<bool>> KhoaNguoiDungAsync(int nguoiDungId);
        Task<ServiceResponse<bool>> MoKhoaNguoiDungAsync(int nguoiDungId);
        Task<ServiceResponse<bool>> DatLaiMatKhauNguoiDungAsync(int nguoiDungId, string matKhauMoi);
        Task<ServiceResponse<NguoiDungStatsDTO>> LayThongKeNguoiDungAsync();
        Task<ServiceResponse<List<VaiTroDTO>>> LayDanhSachVaiTroAsync();
    }

    public class ServiceResponse<T>
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public T? DuLieu { get; set; }
        public List<string> Loi { get; set; } = new List<string>();

        public static ServiceResponse<T> ThanhCongResponse(T duLieu, string thongBao = "")
        {
            return new ServiceResponse<T>
            {
                ThanhCong = true,
                DuLieu = duLieu,
                ThongBao = thongBao
            };
        }

        public static ServiceResponse<T> LoiResponse(string thongBao, List<string>? loi = null)
        {
            return new ServiceResponse<T>
            {
                ThanhCong = false,
                ThongBao = thongBao,
                Loi = loi ?? new List<string>()
            };
        }
    }
} 