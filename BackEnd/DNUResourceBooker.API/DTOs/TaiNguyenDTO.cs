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

    public class TaiNguyenCreateDTO
    {
        [Required(ErrorMessage = "Ten tai nguyen la bat buoc")]
        [StringLength(200, ErrorMessage = "Ten tai nguyen khong duoc vuot qua 200 ky tu")]
        public string TenTaiNguyen { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mota khong duoc vuot qua 1000 ky tu")]
        public string? MoTa { get; set; }

        [StringLength(200, ErrorMessage = "Vi tri khong duoc vuot qua 200 ky tu")]
        public string? ViTri { get; set; }

        [Range(1, 1000, ErrorMessage = "Suc chua phai tu 1 den 1000")]
        public int? SucChua { get; set; }

        [StringLength(500, ErrorMessage = "Duong dan anh khong duoc vuot qua 500 ky tu")]
        public string? AnhMinhHoa { get; set; }

        [Required(ErrorMessage = "Loai tai nguyen la bat buoc")]
        public int LoaiTaiNguyenId { get; set; }
    }

    public class TaiNguyenUpdateDTO
    {
        [Required(ErrorMessage = "Ten tai nguyen la bat buoc")]
        [StringLength(200, ErrorMessage = "Ten tai nguyen khong duoc vuot qua 200 ky tu")]
        public string TenTaiNguyen { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mota khong duoc vuot qua 1000 ky tu")]
        public string? MoTa { get; set; }

        [StringLength(200, ErrorMessage = "Vi tri khong duoc vuot qua 200 ky tu")]
        public string? ViTri { get; set; }

        [Range(1, 1000, ErrorMessage = "Suc chua phai tu 1 den 1000")]
        public int? SucChua { get; set; }

        [StringLength(500, ErrorMessage = "Duong dan anh khong duoc vuot qua 500 ky tu")]
        public string? AnhMinhHoa { get; set; }

        public bool KhaDung { get; set; }
        public bool DangBaoTri { get; set; }

        [StringLength(500, ErrorMessage = "Ghi chu bao tri khong duoc vuot qua 500 ky tu")]
        public string? GhiChuBaoTri { get; set; }

        [Required(ErrorMessage = "Loai tai nguyen la bat buoc")]
        public int LoaiTaiNguyenId { get; set; }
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