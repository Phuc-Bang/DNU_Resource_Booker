using DNUResourceBooker.API.Models;

namespace DNUResourceBooker.API.Services
{
    public interface IJwtService
    {
        string TaoJwtToken(NguoiDung nguoiDung);
        int LayNguoiDungIdTuToken(string token);
        string LayEmailTuToken(string token);
        bool XacThucToken(string token);
    }
} 