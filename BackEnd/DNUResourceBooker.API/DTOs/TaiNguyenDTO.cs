using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class TaiNguyenDTO
    {
        public int TaiNguyenId { get; set; }
        public string TenTaiNguyen { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public string? ViTri { get; set; }
        public int? SucChua { get; set; }
        public string? AnhMinhHoa { get; set; }
        public bool KhaDung { get; set; }
        public bool DangBaoTri { get; set; }
        public string? GhiChuBaoTri { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int LoaiTaiNguyenId { get; set; }
        public string TenLoaiTaiNguyen { get; set; } = string.Empty;
        public string? IconLoai { get; set; }
        public string? MoTaLoai { get; set; }
        
        // Thống kê
        public int TongLuotDat { get; set; }
        public int LuotDatHomNay { get; set; }
        public int LuotDatTuanNay { get; set; }
        public string TyLeSuDung { get; set; } = "0%";
    }

    public class TaiNguyenSearchDTO
    {
        public string? TenTaiNguyen { get; set; }
        public string? ViTri { get; set; }
        public int? LoaiTaiNguyenId { get; set; }
        public int? SucChuaMin { get; set; }
        public int? SucChuaMax { get; set; }
        public bool? KhaDung { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
} 