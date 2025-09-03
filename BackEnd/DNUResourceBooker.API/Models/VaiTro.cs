using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.Models
{
    public class VaiTro
    {
        [Key]
        public int VaiTroId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string TenVaiTro { get; set; } = string.Empty; // Admin, User
        
        [StringLength(200)]
        public string? MoTa { get; set; }
        
        // Navigation properties
        public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
    }
} 