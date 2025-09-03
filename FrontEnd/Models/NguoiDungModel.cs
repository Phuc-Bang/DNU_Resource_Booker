namespace DNUResourceBooker.Web.Models
{
    public class NguoiDungModel
    {
        public int NguoiDungId { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public bool TrangThaiHoatDong { get; set; } = true;
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public bool EmailDaXacThuc { get; set; } = false;
    }
} 