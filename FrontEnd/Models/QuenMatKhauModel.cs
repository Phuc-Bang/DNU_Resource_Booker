using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.Web.Models
{
    public class QuenMatKhauModel
    {
        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;
    }
} 