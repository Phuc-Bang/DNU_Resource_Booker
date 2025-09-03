namespace DNUResourceBooker.API.DTOs
{
    public class ServiceResponse<T>
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public T? DuLieu { get; set; }
        public List<string> Loi { get; set; } = new List<string>();

        public static ServiceResponse<T> ThanhCongResponse(T duLieu, string thongBao = "")
        {
            return new ServiceResponse<T>
            {
                ThanhCong = true,
                DuLieu = duLieu,
                ThongBao = thongBao
            };
        }

        public static ServiceResponse<T> LoiResponse(string thongBao, List<string>? loi = null)
        {
            return new ServiceResponse<T>
            {
                ThanhCong = false,
                ThongBao = thongBao,
                Loi = loi ?? new List<string>()
            };
        }
    }
}
