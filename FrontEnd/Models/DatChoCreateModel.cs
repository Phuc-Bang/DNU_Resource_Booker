using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.Web.Models
{
    public class DatChoCreateModel
    {
        public int NguoiDungId { get; set; }

        [Required(ErrorMessage = "Tài nguyên là bắt buộc")]
        [Display(Name = "Tài nguyên")]
        public int TaiNguyenId { get; set; }

        [Required(ErrorMessage = "Thời gian bắt đầu là bắt buộc")]
        [Display(Name = "Thời gian bắt đầu")]
        [DataType(DataType.DateTime)]
        public DateTime ThoiGianBatDau { get; set; } = DateTime.Now.AddHours(1);

        [Required(ErrorMessage = "Thời gian kết thúc là bắt buộc")]
        [Display(Name = "Thời gian kết thúc")]
        [DataType(DataType.DateTime)]
        public DateTime ThoiGianKetThuc { get; set; } = DateTime.Now.AddHours(2);

        [Required(ErrorMessage = "Mục đích sử dụng là bắt buộc")]
        [StringLength(500, ErrorMessage = "Mục đích sử dụng không được vượt quá 500 ký tự")]
        [Display(Name = "Mục đích sử dụng")]
        public string MucDichSuDung { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Ghi chú không được vượt quá 1000 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }
    }
} 