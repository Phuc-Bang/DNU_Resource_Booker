using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNUResourceBooker.API.Models
{
    public class TaiNguyen
    {
        [Key]
        public int TaiNguyenId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string TenTaiNguyen { get; set; } = string.Empty; // Phong H1-201, May chieu Epson...
        
        [StringLength(1000)]
        public string? MoTa { get; set; }
        
        [StringLength(200)]
        public string? ViTri { get; set; } // Toa nha H1, Tang 2
        
        public int? SucChua { get; set; } // So nguoi toi da (neu la phong)
        
        [StringLength(500)]
        public string? AnhMinhHoa { get; set; } // Duong dan anh
        
        public bool KhaDung { get; set; } = true; // Trang thai kha dung chung
        
        public bool DangBaoTri { get; set; } = false; // Dang bao tri hay khong
        
        [StringLength(500)]
        public string? GhiChuBaoTri { get; set; } // Ghi chu khi bao tri
        
        public DateTime NgayTao { get; set; }
        
        public DateTime? NgayCapNhat { get; set; }
        
        // Foreign key
        public int LoaiTaiNguyenId { get; set; }
        
        // Navigation properties
        [ForeignKey("LoaiTaiNguyenId")]
        public virtual LoaiTaiNguyen LoaiTaiNguyen { get; set; } = null!;
        
        public virtual ICollection<LichTaiNguyen> LichTaiNguyens { get; set; } = new List<LichTaiNguyen>();
    }
} 