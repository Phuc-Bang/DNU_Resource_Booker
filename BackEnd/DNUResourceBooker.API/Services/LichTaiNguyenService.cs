using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DNUResourceBooker.API.Services
{
    public class LichTaiNguyenService : ILichTaiNguyenService
    {
        private readonly DNUContext _context;
        public LichTaiNguyenService(DNUContext context)
        {
            _context = context;
        }

        // Lay danh sach lich dat theo dieu kien tim kiem
        public async Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayDanhSachLichDatAsync(LichTaiNguyenSearchDTO searchDTO)
        {
            var query = _context.LichTaiNguyens.Include(x => x.NguoiDung).Include(x => x.TaiNguyen).ThenInclude(t => t.LoaiTaiNguyen).Include(x => x.NguoiDuyet).AsQueryable();
            if (searchDTO.NguoiDungId.HasValue)
                query = query.Where(x => x.NguoiDungId == searchDTO.NguoiDungId);
            if (searchDTO.TaiNguyenId.HasValue)
                query = query.Where(x => x.TaiNguyenId == searchDTO.TaiNguyenId);
            if (!string.IsNullOrEmpty(searchDTO.TrangThaiDatCho))
                query = query.Where(x => x.TrangThaiDatCho == searchDTO.TrangThaiDatCho);
            if (searchDTO.TuNgay.HasValue)
                query = query.Where(x => x.ThoiGianBatDau >= searchDTO.TuNgay);
            if (searchDTO.DenNgay.HasValue)
                query = query.Where(x => x.ThoiGianKetThuc <= searchDTO.DenNgay);
            var list = await query.Skip((searchDTO.Page - 1) * searchDTO.PageSize).Take(searchDTO.PageSize)
                .Select(x => new LichTaiNguyenDTO
                {
                    LichTaiNguyenId = x.LichTaiNguyenId,
                    NguoiDungId = x.NguoiDungId,
                    TaiNguyenId = x.TaiNguyenId,
                    ThoiGianBatDau = x.ThoiGianBatDau,
                    ThoiGianKetThuc = x.ThoiGianKetThuc,
                    MucDichSuDung = x.MucDichSuDung,
                    GhiChu = x.GhiChu,
                    TrangThaiDatCho = x.TrangThaiDatCho,
                    NgayTao = x.NgayTao,
                    NgayDuyet = x.NgayDuyet,
                    LyDoTuChoi = x.LyDoTuChoi,
                    HoTenNguoiDat = x.NguoiDung.HoTen,
                    EmailNguoiDat = x.NguoiDung.Email,
                    TenTaiNguyen = x.TaiNguyen.TenTaiNguyen,
                    ViTriTaiNguyen = x.TaiNguyen.ViTri,
                    TenLoaiTaiNguyen = x.TaiNguyen.LoaiTaiNguyen.TenLoai,
                    HoTenNguoiDuyet = x.NguoiDuyet != null ? x.NguoiDuyet.HoTen : null
                }).ToListAsync();
            
            // Debug logging
            Console.WriteLine($"[LichTaiNguyenService] LayDanhSachLichDatAsync - Số lượng kết quả: {list.Count}");
            if (list.Any())
            {
                var first = list.First();
                Console.WriteLine($"[LichTaiNguyenService] Item đầu tiên: ID={first.LichTaiNguyenId}, NguoiDat={first.HoTenNguoiDat}, TaiNguyen={first.TenTaiNguyen}, TrangThai={first.TrangThaiDatCho}");
            }
            
            return ServiceResponse<List<LichTaiNguyenDTO>>.ThanhCongResponse(list);
        }

        // Lay chi tiet lich dat theo id
        public async Task<ServiceResponse<LichTaiNguyenDTO>> LayLichDatTheoIdAsync(int lichTaiNguyenId)
        {
            var x = await _context.LichTaiNguyens.Include(l => l.NguoiDung).Include(l => l.TaiNguyen).ThenInclude(t => t.LoaiTaiNguyen).Include(l => l.NguoiDuyet).FirstOrDefaultAsync(l => l.LichTaiNguyenId == lichTaiNguyenId);
            if (x == null)
                return ServiceResponse<LichTaiNguyenDTO>.LoiResponse("Khong tim thay lich dat");
            var dto = new LichTaiNguyenDTO
            {
                LichTaiNguyenId = x.LichTaiNguyenId,
                NguoiDungId = x.NguoiDungId,
                TaiNguyenId = x.TaiNguyenId,
                ThoiGianBatDau = x.ThoiGianBatDau,
                ThoiGianKetThuc = x.ThoiGianKetThuc,
                MucDichSuDung = x.MucDichSuDung,
                GhiChu = x.GhiChu,
                TrangThaiDatCho = x.TrangThaiDatCho,
                NgayTao = x.NgayTao,
                NgayDuyet = x.NgayDuyet,
                LyDoTuChoi = x.LyDoTuChoi,
                HoTenNguoiDat = x.NguoiDung.HoTen,
                EmailNguoiDat = x.NguoiDung.Email,
                TenTaiNguyen = x.TaiNguyen.TenTaiNguyen,
                ViTriTaiNguyen = x.TaiNguyen.ViTri,
                TenLoaiTaiNguyen = x.TaiNguyen.LoaiTaiNguyen.TenLoai,
                HoTenNguoiDuyet = x.NguoiDuyet != null ? x.NguoiDuyet.HoTen : null
            };
            return ServiceResponse<LichTaiNguyenDTO>.ThanhCongResponse(dto);
        }

        // Dat cho (kiem tra xung dot)
        public async Task<ServiceResponse<LichTaiNguyenDTO>> DatChoAsync(int nguoiDungId, LichTaiNguyenCreateDTO createDTO)
        {
            // Kiem tra xung dot lich
            var trungLich = await _context.LichTaiNguyens.AnyAsync(x => x.TaiNguyenId == createDTO.TaiNguyenId && x.TrangThaiDatCho == "Approved" &&
                ((createDTO.ThoiGianBatDau < x.ThoiGianKetThuc && createDTO.ThoiGianKetThuc > x.ThoiGianBatDau)));
            if (trungLich)
                return ServiceResponse<LichTaiNguyenDTO>.LoiResponse("Khung gio nay da co nguoi dat truoc");
            var entity = new LichTaiNguyen
            {
                NguoiDungId = nguoiDungId,
                TaiNguyenId = createDTO.TaiNguyenId,
                ThoiGianBatDau = createDTO.ThoiGianBatDau,
                ThoiGianKetThuc = createDTO.ThoiGianKetThuc,
                MucDichSuDung = createDTO.MucDichSuDung,
                GhiChu = createDTO.GhiChu,
                TrangThaiDatCho = "Pending",
                NgayTao = DateTime.Now
            };
            _context.LichTaiNguyens.Add(entity);
            await _context.SaveChangesAsync();
            return await LayLichDatTheoIdAsync(entity.LichTaiNguyenId);
        }

        // Cap nhat thong tin lich dat
        public async Task<ServiceResponse<LichTaiNguyenDTO>> CapNhatLichDatAsync(int lichTaiNguyenId, LichTaiNguyenUpdateDTO updateDTO)
        {
            var entity = await _context.LichTaiNguyens.FindAsync(lichTaiNguyenId);
            if (entity == null)
                return ServiceResponse<LichTaiNguyenDTO>.LoiResponse("Khong tim thay lich dat");
            entity.MucDichSuDung = updateDTO.MucDichSuDung;
            entity.GhiChu = updateDTO.GhiChu;
            entity.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();
            return await LayLichDatTheoIdAsync(entity.LichTaiNguyenId);
        }

        // Huy lich dat (user)
        public async Task<ServiceResponse<bool>> HuyLichDatAsync(int lichTaiNguyenId, int nguoiDungId)
        {
            var entity = await _context.LichTaiNguyens.FindAsync(lichTaiNguyenId);
            if (entity == null || entity.NguoiDungId != nguoiDungId)
                return ServiceResponse<bool>.LoiResponse("Khong tim thay lich dat hoac khong co quyen");
            if (entity.TrangThaiDatCho == "CancelledByUser" || entity.TrangThaiDatCho == "CancelledByAdmin")
                return ServiceResponse<bool>.LoiResponse("Lich dat da bi huy");
            entity.TrangThaiDatCho = "CancelledByUser";
            entity.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();
            return ServiceResponse<bool>.ThanhCongResponse(true, "Huy thanh cong");
        }

        // Duyet lich dat (admin)
        public async Task<ServiceResponse<bool>> DuyetLichDatAsync(int lichTaiNguyenId, int adminId, LichTaiNguyenDuyetDTO duyetDTO)
        {
            var entity = await _context.LichTaiNguyens.FindAsync(lichTaiNguyenId);
            if (entity == null)
                return ServiceResponse<bool>.LoiResponse("Khong tim thay lich dat");
            if (entity.TrangThaiDatCho != "Pending")
                return ServiceResponse<bool>.LoiResponse("Chi duoc duyet lich dat dang cho duyet");
            if (duyetDTO.TrangThaiDatCho == "Approved")
            {
                // Kiem tra xung dot truoc khi duyet
                var trungLich = await _context.LichTaiNguyens.AnyAsync(x => x.TaiNguyenId == entity.TaiNguyenId && x.TrangThaiDatCho == "Approved" &&
                    ((entity.ThoiGianBatDau < x.ThoiGianKetThuc && entity.ThoiGianKetThuc > x.ThoiGianBatDau)));
                if (trungLich)
                    return ServiceResponse<bool>.LoiResponse("Khung gio nay da co nguoi dat truoc");
            }
            entity.TrangThaiDatCho = duyetDTO.TrangThaiDatCho;
            entity.LyDoTuChoi = duyetDTO.LyDoTuChoi;
            entity.NguoiDuyetId = adminId;
            entity.NgayDuyet = DateTime.Now;
            entity.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();
            return ServiceResponse<bool>.ThanhCongResponse(true, "Duyet thanh cong");
        }

        // Lay lich kha dung cua tai nguyen (cac khoang thoi gian chua co ai dat)
        public async Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayLichKhaDungAsync(LichTaiNguyenKhaDungDTO khaDungDTO)
        {
            var lichDaDat = await _context.LichTaiNguyens.Where(x => x.TaiNguyenId == khaDungDTO.TaiNguyenId && x.TrangThaiDatCho == "Approved" &&
                x.ThoiGianBatDau.Date >= khaDungDTO.TuNgay.Date && x.ThoiGianKetThuc.Date <= khaDungDTO.DenNgay.Date)
                .Select(x => new LichTaiNguyenDTO
                {
                    LichTaiNguyenId = x.LichTaiNguyenId,
                    ThoiGianBatDau = x.ThoiGianBatDau,
                    ThoiGianKetThuc = x.ThoiGianKetThuc,
                    TrangThaiDatCho = x.TrangThaiDatCho
                }).ToListAsync();
            return ServiceResponse<List<LichTaiNguyenDTO>>.ThanhCongResponse(lichDaDat);
        }

        public async Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayDatChoGanDayAsync(int nguoiDungId)
        {
            // Lấy 5 đặt chỗ gần đây nhất của người dùng
            var list = await _context.LichTaiNguyens
                .Where(x => x.NguoiDungId == nguoiDungId)
                .OrderByDescending(x => x.NgayTao)
                .Take(5)
                .Include(x => x.TaiNguyen)
                .Select(x => new LichTaiNguyenDTO
                {
                    LichTaiNguyenId = x.LichTaiNguyenId,
                    NguoiDungId = x.NguoiDungId,
                    TaiNguyenId = x.TaiNguyenId,
                    ThoiGianBatDau = x.ThoiGianBatDau,
                    ThoiGianKetThuc = x.ThoiGianKetThuc,
                    MucDichSuDung = x.MucDichSuDung,
                    GhiChu = x.GhiChu,
                    TrangThaiDatCho = x.TrangThaiDatCho,
                    NgayTao = x.NgayTao,
                    TenTaiNguyen = x.TaiNguyen.TenTaiNguyen
                }).ToListAsync();
            return ServiceResponse<List<LichTaiNguyenDTO>>.ThanhCongResponse(list);
        }
    }
} 