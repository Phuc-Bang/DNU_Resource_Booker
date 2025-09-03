using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DNUResourceBooker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NguoiDungController : ControllerBase
    {
        private readonly INguoiDungService _nguoiDungService;
        public NguoiDungController(INguoiDungService nguoiDungService)
        {
            _nguoiDungService = nguoiDungService;
        }

        // Existing methods
        [HttpGet("thong-tin")]
        public async Task<IActionResult> LayThongTin()
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _nguoiDungService.LayThongTinNguoiDungAsync(nguoiDungId);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("cap-nhat")] 
        public async Task<IActionResult> CapNhatThongTin([FromBody] NguoiDungUpdateDTO dto)
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _nguoiDungService.CapNhatThongTinAsync(nguoiDungId, dto);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("doi-mat-khau")]
        public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauDTO dto)
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _nguoiDungService.DoiMatKhauAsync(nguoiDungId, dto);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _nguoiDungService.LayThongTinNguoiDungAsync(nguoiDungId);
            if (!result.ThanhCong || result.DuLieu == null) return NotFound();
            return Ok(result.DuLieu);
        }

        // Admin User Management endpoints
        [HttpGet("admin/danh-sach")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LayDanhSachNguoiDung([FromQuery] NguoiDungSearchDTO searchDTO)
        {
            var result = await _nguoiDungService.LayDanhSachNguoiDungAsync(searchDTO);
            return Ok(result);
        }

        [HttpPost("admin/tao")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TaoNguoiDung([FromBody] NguoiDungCreateDTO createDTO)
        {
            var result = await _nguoiDungService.TaoNguoiDungAsync(createDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return CreatedAtAction(nameof(LayThongTinNguoiDung), new { id = result.DuLieu!.NguoiDungId }, result);
        }

        [HttpGet("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LayThongTinNguoiDung(int id)
        {
            var result = await _nguoiDungService.LayThongTinNguoiDungAsync(id);
            if (!result.ThanhCong) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CapNhatNguoiDung(int id, [FromBody] NguoiDungAdminUpdateDTO updateDTO)
        {
            var result = await _nguoiDungService.CapNhatNguoiDungAsync(id, updateDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> XoaNguoiDung(int id)
        {
            var result = await _nguoiDungService.XoaNguoiDungAsync(id);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("admin/{id}/khoa")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> KhoaNguoiDung(int id)
        {
            var result = await _nguoiDungService.KhoaNguoiDungAsync(id);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("admin/{id}/mo-khoa")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MoKhoaNguoiDung(int id)
        {
            var result = await _nguoiDungService.MoKhoaNguoiDungAsync(id);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("admin/{id}/dat-lai-mat-khau")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DatLaiMatKhauNguoiDung(int id, [FromBody] string matKhauMoi)
        {
            var result = await _nguoiDungService.DatLaiMatKhauNguoiDungAsync(id, matKhauMoi);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("admin/thong-ke")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LayThongKeNguoiDung()
        {
            var result = await _nguoiDungService.LayThongKeNguoiDungAsync();
            return Ok(result);
        }

        [HttpGet("admin/vai-tro")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LayDanhSachVaiTro()
        {
            var result = await _nguoiDungService.LayDanhSachVaiTroAsync();
            return Ok(result);
        }
    }
} 