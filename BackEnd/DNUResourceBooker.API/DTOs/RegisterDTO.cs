using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Email la bat buoc")]
        [EmailAddress(ErrorMessage = "Email khong hop le")]
        [StringLength(100, ErrorMessage = "Email khong duoc vuot qua 100 ky tu")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mat khau la bat buoc")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mat khau phai tu 6 den 100 ky tu")]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Xac nhan mat khau la bat buoc")]
        [Compare("MatKhau", ErrorMessage = "Mat khau xac nhan khong khop")]
        public string XacNhanMatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ho ten la bat buoc")]
        [StringLength(100, ErrorMessage = "Ho ten khong duoc vuot qua 100 ky tu")]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "So dien thoai khong duoc vuot qua 20 ky tu")]
        public string? SoDienThoai { get; set; }

        [StringLength(200, ErrorMessage = "Dia chi khong duoc vuot qua 200 ky tu")]
        public string? DiaChi { get; set; }

        [StringLength(20, ErrorMessage = "Ma sinh vien khong duoc vuot qua 20 ky tu")]
        public string? MaSinhVien { get; set; }

        [StringLength(50, ErrorMessage = "Khoa khong duoc vuot qua 50 ky tu")]
        public string? Khoa { get; set; }
    }
} 