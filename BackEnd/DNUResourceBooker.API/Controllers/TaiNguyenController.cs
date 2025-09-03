using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DNUResourceBooker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaiNguyenController : ControllerBase
    {
        private readonly ITaiNguyenService _taiNguyenService;
        public TaiNguyenController(ITaiNguyenService taiNguyenService)
        {
            _taiNguyenService = taiNguyenService;
        }

        // Lay danh sach tai nguyen (co the tim kiem, loc)
        [HttpGet]
        public async Task<IActionResult> LayDanhSachTaiNguyen([FromQuery] TaiNguyenSearchDTO searchDTO)
        {
            var result = await _taiNguyenService.LayDanhSachTaiNguyenAsync(searchDTO);
            return Ok(result);
        }

        // Lay chi tiet tai nguyen theo id
        [HttpGet("{id}")]
        public async Task<IActionResult> LayTaiNguyenTheoId(int id)
        {
            var result = await _taiNguyenService.LayTaiNguyenTheoIdAsync(id);
            if (!result.ThanhCong) return NotFound(result);
            return Ok(result);
        }

        // Lay chi tiet tai nguyen voi thong tin mo rong
        [HttpGet("{id}/chitiet")]
        public async Task<IActionResult> LayTaiNguyenChiTiet(int id)
        {
            var result = await _taiNguyenService.LayTaiNguyenChiTietAsync(id);
            if (!result.ThanhCong) return NotFound(result);
            return Ok(result);
        }

        // Lay lich su dat cho cua tai nguyen
        [HttpGet("lichsu-datcho")]
        public async Task<IActionResult> LayLichSuDatCho([FromQuery] int taiNguyenId, [FromQuery] DateTime? tuNgay, [FromQuery] DateTime? denNgay)
        {
            var result = await _taiNguyenService.LayLichSuDatChoAsync(taiNguyenId, tuNgay, denNgay);
            return Ok(result);
        }

        // Lay thong ke tai nguyen
        [HttpGet("{id}/thongke")]
        public async Task<IActionResult> LayThongKeTaiNguyen(int id)
        {
            var result = await _taiNguyenService.LayThongKeTaiNguyenAsync(id);
            return Ok(result);
        }

        // Lay lich dat cua tai nguyen
        [HttpGet("{id}/lich")]
        public async Task<IActionResult> LayLichDatCuaTaiNguyen(int id)
        {
            var result = await _taiNguyenService.LayLichDatCuaTaiNguyenAsync(id);
            return Ok(result);
        }

        // Lay danh sach loai tai nguyen
        [HttpGet("loai")]
        public async Task<IActionResult> LayDanhSachLoaiTaiNguyen()
        {
            var result = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();
            return Ok(result);
        }

        // Them moi tai nguyen (chi Admin)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ThemTaiNguyen([FromBody] TaiNguyenCreateDTO createDTO)
        {
            var result = await _taiNguyenService.ThemTaiNguyenAsync(createDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return CreatedAtAction(nameof(LayTaiNguyenTheoId), new { id = result.DuLieu!.TaiNguyenId }, result);
        }

        // Cap nhat tai nguyen (chi Admin)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CapNhatTaiNguyen(int id, [FromBody] TaiNguyenUpdateDTO updateDTO)
        {
            var result = await _taiNguyenService.CapNhatTaiNguyenAsync(id, updateDTO);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Xoa tai nguyen (chi Admin)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> XoaTaiNguyen(int id)
        {
            var result = await _taiNguyenService.XoaTaiNguyenAsync(id);
            if (!result.ThanhCong) return BadRequest(result);
            return Ok(result);
        }

        // Lấy danh sách tài nguyên phổ biến
        [HttpGet("phobien")]
        public async Task<IActionResult> LayTaiNguyenPhoBien()
        {
            var result = await _taiNguyenService.LayTaiNguyenPhoBienAsync();
            if (!result.ThanhCong || result.DuLieu == null) return BadRequest(result);
            return Ok(result.DuLieu); // Trả về danh sách tài nguyên phổ biến
        }
    }
} 