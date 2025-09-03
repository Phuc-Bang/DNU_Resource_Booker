using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class LoaiTaiNguyenDTO
    {
        public int LoaiTaiNguyenId { get; set; }
        public string TenLoai { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public string? Icon { get; set; }
        public bool TrangThaiHoatDong { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class LoaiTaiNguyenCreateDTO
    {
        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; } = string.Empty;
        [StringLength(500)]
        public string? MoTa { get; set; }
        [StringLength(100)]
        public string? Icon { get; set; }
        public bool TrangThaiHoatDong { get; set; } = true;
    }

    public class LoaiTaiNguyenUpdateDTO
    {
        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; } = string.Empty;
        [StringLength(500)]
        public string? MoTa { get; set; }
        [StringLength(100)]
        public string? Icon { get; set; }
        public bool TrangThaiHoatDong { get; set; } = true;
    }

    public class ThongKeNguoiDungDTO
    {
        public int TongNguoiDung { get; set; }
        public int NguoiDungMoi { get; set; }
        public int ChuaXacThuc { get; set; }
        public int DaKhoa { get; set; }
    }

    public class ThongKeTaiNguyenDTO
    {
        public int TongSoTaiNguyen { get; set; }
        public int TaiNguyenKhaDung { get; set; }
        public int TaiNguyenDangBaoTri { get; set; }
        public int TaiNguyenDangSuDung { get; set; }
        public double TyLeKhaDung { get; set; }
        public List<TaiNguyenDTO> TaiNguyenPhoBien { get; set; } = new List<TaiNguyenDTO>();
        public List<LoaiTaiNguyenDTO> LoaiTaiNguyen { get; set; } = new List<LoaiTaiNguyenDTO>();
    }
} 