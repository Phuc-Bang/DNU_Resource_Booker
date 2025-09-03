namespace DNUResourceBooker.Web.Services.Shared
{
    // Wrapper class để đồng bộ với backend ServiceResponse
    public class ServiceResponse<T>
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public T? DuLieu { get; set; }
        public List<string> Loi { get; set; } = new List<string>();
    }
} 