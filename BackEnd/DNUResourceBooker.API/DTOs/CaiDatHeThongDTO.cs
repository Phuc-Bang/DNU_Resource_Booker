using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class CaiDatHeThongDTO
    {
        [Required(ErrorMessage = "Tên hệ thống là bắt buộc")]
        public string TenHeThong { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Mô tả hệ thống là bắt buộc")]
        public string MoTaHeThong { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email liên hệ là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string EmailLienHe { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Số điện thoại liên hệ là bắt buộc")]
        public string SoDienThoaiLienHe { get; set; } = string.Empty;
        
        public string? DiaChiLienHe { get; set; }
        
        [Range(1, 24, ErrorMessage = "Thời gian đặt chỗ tối đa phải từ 1-24 giờ")]
        public int ThoiGianDatChoToiDa { get; set; } = 24;
        
        [Range(1, 7, ErrorMessage = "Số ngày đặt trước tối đa phải từ 1-7 ngày")]
        public int SoNgayDatTruocToiDa { get; set; } = 7;
        
        public bool ChoPhepDatChoTuDong { get; set; } = false;
        
        public bool GuiEmailThongBao { get; set; } = true;
        
        public string? ThongBaoChung { get; set; }
    }
} 