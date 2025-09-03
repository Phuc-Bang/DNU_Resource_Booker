using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class TaiNguyenUpdateDTO
    {
        [Required]
        [StringLength(200)]
        public string TenTaiNguyen { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? MoTa { get; set; }
        
        [StringLength(200)]
        public string? ViTri { get; set; }
        
        public int? SucChua { get; set; }
        
        [StringLength(500)]
        public string? AnhMinhHoa { get; set; }
        
        public bool KhaDung { get; set; } = true;
        
        public bool DangBaoTri { get; set; } = false;
        
        [StringLength(500)]
        public string? GhiChuBaoTri { get; set; }
        
        [Required]
        public int LoaiTaiNguyenId { get; set; }
    }
} 