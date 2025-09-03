namespace DNUResourceBooker.Web.Models
{
    public class TaiNguyenModel
    {
        public int TaiNguyenId { get; set; }
        public string TenTaiNguyen { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public string ViTri { get; set; } = string.Empty;
        public int? SucChua { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string LoaiTaiNguyen { get; set; } = string.Empty;
        public string HinhAnh { get; set; } = string.Empty;
        public string AnhMinhHoa { get; set; } = string.Empty;
        public bool KhaDung { get; set; } = true;
        public bool DangBaoTri { get; set; } = false;
        
        // Các trường mới từ backend
        public string? GhiChuBaoTri { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int LoaiTaiNguyenId { get; set; }
        
        // Thông tin loại tài nguyên
        public string? TenLoai { get; set; }
        public string? Icon { get; set; }
        public string? MoTaLoai { get; set; }
        public string? TenLoaiTaiNguyen { get; set; }
        public string? IconLoai { get; set; }
        
        // Thống kê
        public int TongLuotDat { get; set; }
        public int LuotDatHomNay { get; set; }
        public int LuotDatTuanNay { get; set; }
        public string TyLeSuDung { get; set; } = "0%";
        
        // Lịch sử đặt chỗ gần đây
        public List<LichTaiNguyenModel> LichSuDatCho { get; set; } = new List<LichTaiNguyenModel>();

        // Thông tin model thiết bị (nếu có)
        public string? Model { get; set; }
        
        // Properties cho backward compatibility
        public int Id => TaiNguyenId;
        public string Ten => TenTaiNguyen;
    }
    
    public class LichTaiNguyenModel
    {
        public int LichTaiNguyenId { get; set; }
        public string HoTenNguoiDat { get; set; } = string.Empty;
        public string EmailNguoiDat { get; set; } = string.Empty;
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string MucDichSuDung { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
        public string TrangThaiDatCho { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; }
        public string? HoTenNguoiDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string? LyDoTuChoi { get; set; }
    }
} 