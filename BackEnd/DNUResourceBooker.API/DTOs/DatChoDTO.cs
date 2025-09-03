using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class DatChoDTO
    {
        public int DatChoId { get; set; }
        public int NguoiDungId { get; set; }
        public int TaiNguyenId { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string TrangThaiDatCho { get; set; } = "Pending";
        public string? LyDoTuChoi { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public NguoiDungDTO? NguoiDung { get; set; }
        public TaiNguyenDTO? TaiNguyen { get; set; }
    }

    public class DatChoSearchDTO
    {
        public string? SearchTerm { get; set; }
        public int? NguoiDungId { get; set; }
        public int? TaiNguyenId { get; set; }
        public string? TrangThai { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class TuChoiDatChoDTO
    {
        [Required]
        public string LyDoTuChoi { get; set; } = string.Empty;
    }

    public class DuyetDatChoDTO
    {
        [Required]
        public string TrangThai { get; set; } = string.Empty;
        public string? LyDoTuChoi { get; set; }
    }
} 