namespace DNUResourceBooker.API.DTOs
{
    public class NguoiDungDTO
    {
        public int NguoiDungId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? MaSinhVien { get; set; }
        public string? Khoa { get; set; }
        public bool DaXacThucEmail { get; set; }
        public DateTime NgayTao { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
    }

    public class NguoiDungUpdateDTO
    {
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? MaSinhVien { get; set; }
        public string? Khoa { get; set; }
    }

    public class DoiMatKhauDTO
    {
        public string MatKhauCu { get; set; } = string.Empty;
        public string MatKhauMoi { get; set; } = string.Empty;
        public string XacNhanMatKhauMoi { get; set; } = string.Empty;
    }

    // DTOs cho Admin User Management
    public class NguoiDungCreateDTO
    {
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? MaSinhVien { get; set; }
        public string? Khoa { get; set; }
        public int VaiTroId { get; set; }
        public bool GuiEmailXacThuc { get; set; } = true;
    }

    public class NguoiDungAdminUpdateDTO
    {
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? MaSinhVien { get; set; }
        public string? Khoa { get; set; }
        public int VaiTroId { get; set; }
        public bool TrangThaiHoatDong { get; set; }
    }

    public class NguoiDungSearchDTO
    {
        public string? SearchTerm { get; set; }
        public int? VaiTroId { get; set; }
        public bool? TrangThaiHoatDong { get; set; }
        public bool? DaXacThucEmail { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class NguoiDungListDTO
    {
        public List<NguoiDungDTO> NguoiDungs { get; set; } = new List<NguoiDungDTO>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class NguoiDungStatsDTO
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int VerifiedUsers { get; set; }
        public int UnverifiedUsers { get; set; }
        public int AdminUsers { get; set; }
        public int RegularUsers { get; set; }
    }

    public class VaiTroDTO
    {
        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public int SoLuongNguoiDung { get; set; }
    }
} 