namespace DNUResourceBooker.API.Services
{
    public class EmailService : IEmailService
    {
        public Task<bool> GuiEmailXacThucAsync(string email, string maXacThuc, string hoTen)
        {
            // Giai lap gui email xac thuc
            Console.WriteLine($"[EMAIL] Gui xac thuc den {email} - Xin chao {hoTen}, ma xac thuc: {maXacThuc}");
            return Task.FromResult(true);
        }

        public Task<bool> GuiEmailQuenMatKhauAsync(string email, string maXacThuc, string hoTen)
        {
            // Giai lap gui email quen mat khau
            Console.WriteLine($"[EMAIL] Gui quen mat khau den {email} - Xin chao {hoTen}, ma xac thuc: {maXacThuc}");
            return Task.FromResult(true);
        }

        public Task<bool> GuiEmailThongBaoAsync(string email, string tieuDe, string noiDung)
        {
            // Giai lap gui email thong bao
            Console.WriteLine($"[EMAIL] Gui thong bao den {email} - {tieuDe}: {noiDung}");
            return Task.FromResult(true);
        }
    }
} 