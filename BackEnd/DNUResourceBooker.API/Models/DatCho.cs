using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNUResourceBooker.API.Models
{
    public class DatCho
    {
        [Key]
        public int DatChoId { get; set; }
        
        public int NguoiDungId { get; set; }
        
        public int TaiNguyenId { get; set; }
        
        public DateTime ThoiGianBatDau { get; set; }
        
        public DateTime ThoiGianKetThuc { get; set; }
        
        [StringLength(500)]
        public string? LyDo { get; set; }
        
        [StringLength(20)]
        public string TrangThaiDatCho { get; set; } = "Pending";
        
        public int? NguoiDuyetId { get; set; }
        
        public DateTime? ThoiGianDuyet { get; set; }
        
        [StringLength(500)]
        public string? GhiChuDuyet { get; set; }
        
        public DateTime NgayTao { get; set; }
        
        public DateTime? NgayCapNhat { get; set; }
        
        // Navigation properties
        [ForeignKey("NguoiDungId")]
        public virtual NguoiDung NguoiDung { get; set; } = null!;
        
        [ForeignKey("TaiNguyenId")]
        public virtual TaiNguyen TaiNguyen { get; set; } = null!;
        
        [ForeignKey("NguoiDuyetId")]
        public virtual NguoiDung? NguoiDuyet { get; set; }
    }
} 