using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.Web.Models
{
    public class TaiNguyenCreateModel
    {
        [Required(ErrorMessage = "Tên tài nguyên là bắt buộc")]
        [StringLength(200, ErrorMessage = "Tên tài nguyên không được vượt quá 200 ký tự")]
        [Display(Name = "Tên tài nguyên")]
        public string TenTaiNguyen { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [Required(ErrorMessage = "Vị trí là bắt buộc")]
        [StringLength(200, ErrorMessage = "Vị trí không được vượt quá 200 ký tự")]
        [Display(Name = "Vị trí")]
        public string ViTri { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sức chứa là bắt buộc")]
        [Range(1, 1000, ErrorMessage = "Sức chứa phải từ 1 đến 1000")]
        [Display(Name = "Sức chứa")]
        public int SucChua { get; set; }

        [StringLength(500, ErrorMessage = "Đường dẫn ảnh không được vượt quá 500 ký tự")]
        [Display(Name = "Ảnh minh họa")]
        public string? AnhMinhHoa { get; set; }

        [Required(ErrorMessage = "Loại tài nguyên là bắt buộc")]
        [Display(Name = "Loại tài nguyên")]
        public int LoaiTaiNguyenId { get; set; }

        [Display(Name = "Khả dụng")]
        public bool KhaDung { get; set; } = true;

        [Display(Name = "Đang bảo trì")]
        public bool DangBaoTri { get; set; } = false;

        [StringLength(500, ErrorMessage = "Ghi chú bảo trì không được vượt quá 500 ký tự")]
        [Display(Name = "Ghi chú bảo trì")]
        public string? GhiChuBaoTri { get; set; }
    }
} 