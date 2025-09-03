namespace DNUResourceBooker.API.DTOs
{
    public class VaiTroDTO
    {
        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public int SoLuongNguoiDung { get; set; }
    }
}
