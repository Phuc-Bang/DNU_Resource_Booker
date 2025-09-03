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
    public class DatChoController : ControllerBase
    {
        private readonly ILichTaiNguyenService _lichTaiNguyenService;
        public DatChoController(ILichTaiNguyenService lichTaiNguyenService)
        {
            _lichTaiNguyenService = lichTaiNguyenService;
        }

        // Lay danh sach lich dat (co the loc theo nguoi dung, tai nguyen, trang thai)
        [HttpGet]
        public async Task<IActionResult> LayDanhSachLichDat([FromQuery] LichTaiNguyenSearchDTO searchDTO)
        {
            var result = await _lichTaiNguyenService.LayDanhSachLichDatAsync(searchDTO);
            return Ok(result);
        }

        // Lay chi tiet lich dat theo id
        [HttpGet("{id}")]
        public async Task<IActionResult> LayLichDatTheoId(int id)
        {
            var result = await _lichTaiNguyenService.LayLichDatTheoIdAsync(id);
            if (!result.ThanhCong) return NotFound(result);
            return Ok(result);
        }

        // Dat cho (user)
        [HttpPost("dat-cho")]
        public async Task<IActionResult> DatCho([FromBody] LichTaiNguyenCreateDTO createDTO)
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _lichTaiNguyenService.DatChoAsync(nguoiDungId, createDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return CreatedAtAction(nameof(LayLichDatTheoId), new { id = result.DuLieu!.LichTaiNguyenId }, result);
        }

        // Cap nhat thong tin lich dat (user - chi lich cua minh)
        [HttpPut("{id}")]
        public async Task<IActionResult> CapNhatLichDat(int id, [FromBody] LichTaiNguyenUpdateDTO updateDTO)
        {
            var result = await _lichTaiNguyenService.CapNhatLichDatAsync(id, updateDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Huy lich dat (user - chi lich cua minh)
        [HttpPost("{id}/huy")]
        public async Task<IActionResult> HuyLichDat(int id)
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _lichTaiNguyenService.HuyLichDatAsync(id, nguoiDungId);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Duyet lich dat (admin)
        [HttpPost("{id}/duyet")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DuyetLichDat(int id, [FromBody] LichTaiNguyenDuyetDTO duyetDTO)
        {
            int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _lichTaiNguyenService.DuyetLichDatAsync(id, adminId, duyetDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Lay lich kha dung cua tai nguyen (cac khoang thoi gian chua co ai dat)
        [HttpGet("lich-kha-dung")]
        public async Task<IActionResult> LayLichKhaDung([FromQuery] LichTaiNguyenKhaDungDTO khaDungDTO)
        {
            var result = await _lichTaiNguyenService.LayLichKhaDungAsync(khaDungDTO);
            return Ok(result);
        }

        // Lay lich dat cua nguoi dung hien tai
        [HttpGet("lich-cua-toi")]
        public async Task<IActionResult> LayLichCuaToi([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var searchDTO = new LichTaiNguyenSearchDTO
            {
                NguoiDungId = nguoiDungId,
                Page = page,
                PageSize = pageSize
            };
            var result = await _lichTaiNguyenService.LayDanhSachLichDatAsync(searchDTO);
            return Ok(result);
        }

        // Lấy các đặt chỗ gần đây của người dùng hiện tại
        [HttpGet("gan-day")]
        public async Task<IActionResult> LayDatChoGanDay()
        {
            int nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _lichTaiNguyenService.LayDatChoGanDayAsync(nguoiDungId);
            if (!result.ThanhCong || result.DuLieu == null) return BadRequest(result);
            return Ok(result.DuLieu); // Trả về danh sách đặt chỗ gần đây
        }

        // Lay tat ca dat cho cho admin (co the loc theo trang thai)
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LayTatCaDatCho([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? trangThai = null)
        {
            var searchDTO = new LichTaiNguyenSearchDTO
            {
                Page = page,
                PageSize = pageSize,
                TrangThaiDatCho = trangThai
            };
            var result = await _lichTaiNguyenService.LayDanhSachLichDatAsync(searchDTO);
            return Ok(result);
        }
    }
} 