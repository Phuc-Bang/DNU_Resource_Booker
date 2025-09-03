using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class LichTaiNguyenDTO
    {
        public int LichTaiNguyenId { get; set; }
        public int NguoiDungId { get; set; }
        public int TaiNguyenId { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string? MucDichSuDung { get; set; }
        public string? GhiChu { get; set; }
        public string TrangThaiDatCho { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string? LyDoTuChoi { get; set; }
        
        // Thong tin nguoi dat
        public string HoTenNguoiDat { get; set; } = string.Empty;
        public string EmailNguoiDat { get; set; } = string.Empty;
        
        // Thong tin tai nguyen
        public string TenTaiNguyen { get; set; } = string.Empty;
        public string? ViTriTaiNguyen { get; set; }
        public string TenLoaiTaiNguyen { get; set; } = string.Empty;
        
        // Thong tin nguoi duyet
        public string? HoTenNguoiDuyet { get; set; }
    }

    public class LichTaiNguyenCreateDTO
    {
        [Required(ErrorMessage = "Tai nguyen la bat buoc")]
        public int TaiNguyenId { get; set; }

        [Required(ErrorMessage = "Thoi gian bat dau la bat buoc")]
        public DateTime ThoiGianBatDau { get; set; }

        [Required(ErrorMessage = "Thoi gian ket thuc la bat buoc")]
        public DateTime ThoiGianKetThuc { get; set; }

        [StringLength(500, ErrorMessage = "Muc dich su dung khong duoc vuot qua 500 ky tu")]
        public string? MucDichSuDung { get; set; }

        [StringLength(1000, ErrorMessage = "Ghi chu khong duoc vuot qua 1000 ky tu")]
        public string? GhiChu { get; set; }
    }

    public class LichTaiNguyenUpdateDTO
    {
        [StringLength(500, ErrorMessage = "Muc dich su dung khong duoc vuot qua 500 ky tu")]
        public string? MucDichSuDung { get; set; }

        [StringLength(1000, ErrorMessage = "Ghi chu khong duoc vuot qua 1000 ky tu")]
        public string? GhiChu { get; set; }
    }

    public class LichTaiNguyenDuyetDTO
    {
        [Required(ErrorMessage = "Trang thai duyet la bat buoc")]
        public string TrangThaiDatCho { get; set; } = string.Empty; // Approved hoac CancelledByAdmin

        [StringLength(500, ErrorMessage = "Ly do tu choi khong duoc vuot qua 500 ky tu")]
        public string? LyDoTuChoi { get; set; }
    }

    public class LichTaiNguyenSearchDTO
    {
        public int? NguoiDungId { get; set; }
        public int? TaiNguyenId { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public string? TrangThaiDatCho { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class LichTaiNguyenKhaDungDTO
    {
        public int TaiNguyenId { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
    }
} 