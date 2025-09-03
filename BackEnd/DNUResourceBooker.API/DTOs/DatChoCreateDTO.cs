using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.DTOs
{
    public class DatChoCreateDTO
    {
        [Required]
        public int TaiNguyenId { get; set; }
        
        [Required]
        public DateTime ThoiGianBatDau { get; set; }
        
        [Required]
        public DateTime ThoiGianKetThuc { get; set; }
        
        [StringLength(500)]
        public string? MucDichSuDung { get; set; }
        
        [StringLength(1000)]
        public string? GhiChu { get; set; }
    }
} 