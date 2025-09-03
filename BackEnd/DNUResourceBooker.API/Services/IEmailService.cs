namespace DNUResourceBooker.API.Services
{
    public interface IEmailService
    {
        Task<bool> GuiEmailXacThucAsync(string email, string maXacThuc, string hoTen);
        Task<bool> GuiEmailQuenMatKhauAsync(string email, string maXacThuc, string hoTen);
        Task<bool> GuiEmailThongBaoAsync(string email, string tieuDe, string noiDung);
    }
} 