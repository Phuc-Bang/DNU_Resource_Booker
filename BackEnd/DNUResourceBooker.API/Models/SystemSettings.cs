using System.ComponentModel.DataAnnotations;

namespace DNUResourceBooker.API.Models
{
    public class SystemSettings
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Key { get; set; } = string.Empty;
        
        [Required]
        public string Value { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? Description { get; set; }
        
        [StringLength(50)]
        public string? Category { get; set; }
        
        public DateTime NgayTao { get; set; } = DateTime.Now;
        
        public DateTime? NgayCapNhat { get; set; }
        
        [StringLength(100)]
        public string? NguoiCapNhat { get; set; }
    }
}
