using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNUResourceBooker.API.Models
{
    public class NguoiDung
    {
        [Key]
        public int NguoiDungId { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string MatKhauHash { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string? SoDienThoai { get; set; }
        
        [StringLength(200)]
        public string? DiaChi { get; set; }
        
        [StringLength(20)]
        public string? MaSinhVien { get; set; } // Ma sinh vien hoac ma nhan vien
        
        [StringLength(50)]
        public string? Khoa { get; set; } // Khoa hoc tap hoac phong ban
        
        public bool DaXacThucEmail { get; set; } = false;
        
        public string? MaXacThucEmail { get; set; }
        
        public DateTime? ThoiGianXacThucEmail { get; set; }
        
        public DateTime NgayTao { get; set; }
        
        public DateTime? NgayCapNhat { get; set; }
        
        public bool TrangThaiHoatDong { get; set; } = true;
        
        // Foreign key
        public int VaiTroId { get; set; }
        
        // Navigation properties
        [ForeignKey("VaiTroId")]
        public virtual VaiTro VaiTro { get; set; } = null!;
        
        public virtual ICollection<LichTaiNguyen> LichTaiNguyens { get; set; } = new List<LichTaiNguyen>();
    }
} 