using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DNUResourceBooker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly INguoiDungService _nguoiDungService;
        public AuthController(INguoiDungService nguoiDungService)
        {
            _nguoiDungService = nguoiDungService;
        }

        // Dang ky
        [HttpPost("dang-ky")]
        public async Task<IActionResult> DangKy([FromBody] RegisterDTO dto)
        {
            var result = await _nguoiDungService.DangKyAsync(dto);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Dang nhap
        [HttpPost("dang-nhap")]
        public async Task<IActionResult> DangNhap([FromBody] LoginDTO dto)
        {
            var result = await _nguoiDungService.DangNhapAsync(dto);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Xac thuc email
        [HttpPost("xac-thuc-email")]
        public async Task<IActionResult> XacThucEmail([FromQuery] string email, [FromQuery] string maXacThuc)
        {
            var result = await _nguoiDungService.XacThucEmailAsync(email, maXacThuc);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Gui email xac thuc lai
        [HttpPost("gui-lai-xac-thuc")]
        public async Task<IActionResult> GuiLaiXacThuc([FromQuery] string email)
        {
            var result = await _nguoiDungService.GuiEmailXacThucAsync(email);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Quen mat khau
        [HttpPost("quen-mat-khau")]
        public async Task<IActionResult> QuenMatKhau([FromQuery] string email)
        {
            var result = await _nguoiDungService.GuiEmailQuenMatKhauAsync(email);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Dat lai mat khau
        [HttpPost("dat-lai-mat-khau")]
        public async Task<IActionResult> DatLaiMatKhau([FromQuery] string email, [FromQuery] string maXacThuc, [FromQuery] string matKhauMoi)
        {
            var result = await _nguoiDungService.DatLaiMatKhauAsync(email, maXacThuc, matKhauMoi);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Lấy profile người dùng hiện tại
        [HttpGet("profile")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> GetProfile()
        {
            // Lấy NguoiDungId từ JWT Claims
            var nguoiDungIdClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            if (nguoiDungIdClaim == null || !int.TryParse(nguoiDungIdClaim.Value, out int nguoiDungId))
            {
                return Unauthorized(new { thongBao = "Không xác định được người dùng từ token." });
            }
            var result = await _nguoiDungService.LayThongTinNguoiDungAsync(nguoiDungId);
            if (!result.ThanhCong) return NotFound(result);
            return Ok(result);
        }
    }
} 