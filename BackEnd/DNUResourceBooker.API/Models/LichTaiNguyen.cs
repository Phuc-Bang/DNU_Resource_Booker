using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNUResourceBooker.API.Models
{
    public class LichTaiNguyen
    {
        [Key]
        public int LichTaiNguyenId { get; set; }
        
        // Foreign keys
        public int NguoiDungId { get; set; }
        public int TaiNguyenId { get; set; }
        
        [Required]
        public DateTime ThoiGianBatDau { get; set; }
        
        [Required]
        public DateTime ThoiGianKetThuc { get; set; }
        
        [StringLength(500)]
        public string? MucDichSuDung { get; set; } // Hoc nhom, Hoi thao CLB...
        
        [StringLength(1000)]
        public string? GhiChu { get; set; }
        
        [Required]
        [StringLength(20)]
        public string TrangThaiDatCho { get; set; } = "Pending"; // Pending, Approved, CancelledByUser, CancelledByAdmin, Completed
        
        public DateTime NgayTao { get; set; }
        
        public DateTime? NgayCapNhat { get; set; }
        
        public int? NguoiDuyetId { get; set; } // Admin duyet
        
        public DateTime? NgayDuyet { get; set; }
        
        [StringLength(500)]
        public string? LyDoTuChoi { get; set; } // Ly do tu choi neu co
        
        // Navigation properties
        [ForeignKey("NguoiDungId")]
        public virtual NguoiDung NguoiDung { get; set; } = null!;
        
        [ForeignKey("TaiNguyenId")]
        public virtual TaiNguyen TaiNguyen { get; set; } = null!;
        
        [ForeignKey("NguoiDuyetId")]
        public virtual NguoiDung? NguoiDuyet { get; set; }
    }
} 