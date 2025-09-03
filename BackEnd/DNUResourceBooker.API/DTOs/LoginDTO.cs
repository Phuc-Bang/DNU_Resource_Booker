using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Email la bat buoc")]
        [EmailAddress(ErrorMessage = "Email khong hop le")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mat khau la bat buoc")]
        public string MatKhau { get; set; } = string.Empty;
    }
} 