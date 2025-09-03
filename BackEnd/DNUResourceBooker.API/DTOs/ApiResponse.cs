namespace DNUResourceBooker.API.DTOs
{
    public class ApiResponse<T>
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public T? DuLieu { get; set; }
        public List<string> Loi { get; set; } = new List<string>();

        public static ApiResponse<T> ThanhCongResponse(T duLieu, string thongBao = "")
        {
            return new ApiResponse<T>
            {
                ThanhCong = true,
                DuLieu = duLieu,
                ThongBao = thongBao
            };
        }

        public static ApiResponse<T> LoiResponse(string thongBao, List<string>? loi = null)
        {
            return new ApiResponse<T>
            {
                ThanhCong = false,
                ThongBao = thongBao,
                Loi = loi ?? new List<string>()
            };
        }
    }
} 