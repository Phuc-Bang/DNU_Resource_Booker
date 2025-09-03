using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.Web.Models
{
    public class TaiNguyenSearchModel
    {
        [Display(Name = "Từ khóa tìm kiếm")]
        public string? SearchTerm { get; set; }

        [Display(Name = "Loại tài nguyên")]
        public int? LoaiTaiNguyenId { get; set; }

        [Display(Name = "Vị trí")]
        public string? ViTri { get; set; }

        [Display(Name = "Sức chứa tối thiểu")]
        public int? SucChuaMin { get; set; }

        [Display(Name = "Sức chứa tối đa")]
        public int? SucChuaMax { get; set; }

        [Display(Name = "Chỉ hiển thị tài nguyên khả dụng")]
        public bool ChiKhaDung { get; set; } = true;

        [Display(Name = "Tài nguyên khả dụng")]
        public bool? KhaDung { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
} 