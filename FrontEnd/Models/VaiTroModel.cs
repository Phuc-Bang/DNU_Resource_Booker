namespace DNUResourceBooker.Web.Models
{
    public class VaiTroModel
    {
        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public bool TrangThaiHoatDong { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
