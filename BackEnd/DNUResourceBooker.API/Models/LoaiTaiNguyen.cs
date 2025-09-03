using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.Models
{
    public class LoaiTaiNguyen
    {
        [Key]
        public int LoaiTaiNguyenId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; } = string.Empty; // Phong hoc, May chieu, Laptop...
        
        [StringLength(500)]
        public string? MoTa { get; set; }
        
        [StringLength(100)]
        public string? Icon { get; set; } // Ten icon hoac class CSS
        
        public bool TrangThaiHoatDong { get; set; } = true;
        
        public DateTime NgayTao { get; set; }
        
        // Navigation properties
        public virtual ICollection<TaiNguyen> TaiNguyens { get; set; } = new List<TaiNguyen>();
    }
} 