namespace DNUResourceBooker.API.DTOs
{
    public class ThongKeDTO
    {
        public int TongNguoiDung { get; set; }
        public int TongTaiNguyen { get; set; }
        public int DatChoHomNay { get; set; }
        public int DatChoChoDuyet { get; set; }
        public double TyLeSuDung { get; set; }
        public List<ThongKeTheoNgayDTO> ThongKeTheoNgay { get; set; } = new();
        public List<ThongKeTheoTrangThaiDTO> ThongKeTheoTrangThai { get; set; } = new();
    }

    public class ThongKeTheoNgayDTO
    {
        public DateTime Ngay { get; set; }
        public int SoLuongDatCho { get; set; }
    }

    public class ThongKeTheoTrangThaiDTO
    {
        public string TrangThai { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }
} 