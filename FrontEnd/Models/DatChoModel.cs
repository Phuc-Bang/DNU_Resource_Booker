using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.Web.Models
{
    public class DatChoModel
    {
        public int Id { get; set; }
        public int NguoiDungId { get; set; }
        public int TaiNguyenId { get; set; }
        
        [Required(ErrorMessage = "Thời gian bắt đầu là bắt buộc")]
        public DateTime ThoiGianBatDau { get; set; }
        
        [Required(ErrorMessage = "Thời gian kết thúc là bắt buộc")]
        public DateTime ThoiGianKetThuc { get; set; }
        
        [StringLength(500, ErrorMessage = "Mục đích sử dụng không được vượt quá 500 ký tự")]
        public string? MucDichSuDung { get; set; }
        
        [StringLength(1000, ErrorMessage = "Ghi chú không được vượt quá 1000 ký tự")]
        public string? GhiChu { get; set; }
        
        public string TrangThai { get; set; } = "Pending";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string? LyDoTuChoi { get; set; }
        
        // Thông tin người đặt
        public string HoTenNguoiDat { get; set; } = string.Empty;
        public string EmailNguoiDat { get; set; } = string.Empty;
        
        // Thông tin tài nguyên
        public string TenTaiNguyen { get; set; } = string.Empty;
        public string? ViTriTaiNguyen { get; set; }
        public string TenLoaiTaiNguyen { get; set; } = string.Empty;
        
        // Thông tin người duyệt
        public string? HoTenNguoiDuyet { get; set; }
        
        // Properties cho backward compatibility
        public int LichTaiNguyenId { get; set; }
        public string TrangThaiDatCho { get; set; } = "Pending";
        public DateTime NgaySuDung => ThoiGianBatDau.Date;
        
        // Navigation properties
        public TaiNguyenModel? TaiNguyen { get; set; }
        public NguoiDungModel? NguoiDung { get; set; }
    }
} 