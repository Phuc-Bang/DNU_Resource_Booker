using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.Web.Models
{
    public class UserCreateModel
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [Compare("MatKhau", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string XacNhanMatKhau { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? SoDienThoai { get; set; }

        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        public int VaiTroId { get; set; }

        public string? MaSinhVien { get; set; }

        public string? Khoa { get; set; }

        public string? ChuyenNganh { get; set; }

        public string? Lop { get; set; }

        public string? DiaChi { get; set; }

        public DateTime? NgaySinh { get; set; }

        public string? GioiTinh { get; set; }
    }
}
