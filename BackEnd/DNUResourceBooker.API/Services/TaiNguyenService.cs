using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DNUResourceBooker.API.Services
{
    public class TaiNguyenService : ITaiNguyenService
    {
        private readonly DNUContext _context;
        public TaiNguyenService(DNUContext context)
        {
            _context = context;
        }

        // Lay danh sach tai nguyen theo dieu kien tim kiem
        public async Task<ServiceResponse<List<TaiNguyenDTO>>> LayDanhSachTaiNguyenAsync(TaiNguyenSearchDTO searchDTO)
        {
            var query = _context.TaiNguyens.Include(x => x.LoaiTaiNguyen).AsQueryable();
            if (!string.IsNullOrEmpty(searchDTO.TenTaiNguyen))
            {
                var tenTaiNguyen = searchDTO.TenTaiNguyen;
                query = query.Where(x => x.TenTaiNguyen.Contains(tenTaiNguyen));
            }
            if (!string.IsNullOrEmpty(searchDTO.ViTri))
            {
                var viTri = searchDTO.ViTri;
                query = query.Where(x => x.ViTri != null && x.ViTri.Contains(viTri));
            }
            if (searchDTO.LoaiTaiNguyenId.HasValue)
            {
                query = query.Where(x => x.LoaiTaiNguyenId == searchDTO.LoaiTaiNguyenId.Value);
            }
            if (searchDTO.SucChuaMin.HasValue)
                query = query.Where(x => x.SucChua >= searchDTO.SucChuaMin);
            if (searchDTO.SucChuaMax.HasValue)
                query = query.Where(x => x.SucChua <= searchDTO.SucChuaMax);
            if (searchDTO.KhaDung.HasValue)
                query = query.Where(x => x.KhaDung == searchDTO.KhaDung);
            var list = await query.Skip((searchDTO.Page - 1) * searchDTO.PageSize).Take(searchDTO.PageSize)
                .Select(x => new TaiNguyenDTO
                {
                    TaiNguyenId = x.TaiNguyenId,
                    TenTaiNguyen = x.TenTaiNguyen,
                    MoTa = x.MoTa,
                    ViTri = x.ViTri,
                    SucChua = x.SucChua,
                    AnhMinhHoa = x.AnhMinhHoa,
                    KhaDung = x.KhaDung,
                    DangBaoTri = x.DangBaoTri,
                    GhiChuBaoTri = x.GhiChuBaoTri,
                    NgayTao = x.NgayTao,
                    TenLoaiTaiNguyen = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.TenLoai : string.Empty,
                    IconLoai = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.Icon : null
                }).ToListAsync();
            return ServiceResponse<List<TaiNguyenDTO>>.ThanhCongResponse(list);
        }

        // Lay chi tiet tai nguyen theo id
        public async Task<ServiceResponse<TaiNguyenDTO>> LayTaiNguyenTheoIdAsync(int taiNguyenId)
        {
            var x = await _context.TaiNguyens.Include(t => t.LoaiTaiNguyen).FirstOrDefaultAsync(t => t.TaiNguyenId == taiNguyenId);
            if (x == null)
                return ServiceResponse<TaiNguyenDTO>.LoiResponse("Khong tim thay tai nguyen");
            var dto = new TaiNguyenDTO
            {
                TaiNguyenId = x.TaiNguyenId,
                TenTaiNguyen = x.TenTaiNguyen,
                MoTa = x.MoTa,
                ViTri = x.ViTri,
                SucChua = x.SucChua,
                AnhMinhHoa = x.AnhMinhHoa,
                KhaDung = x.KhaDung,
                DangBaoTri = x.DangBaoTri,
                GhiChuBaoTri = x.GhiChuBaoTri,
                NgayTao = x.NgayTao,
                TenLoaiTaiNguyen = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.TenLoai : string.Empty,
                IconLoai = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.Icon : null
            };
            return ServiceResponse<TaiNguyenDTO>.ThanhCongResponse(dto);
        }

        // Lay chi tiet tai nguyen voi thong tin mo rong
        public async Task<ServiceResponse<TaiNguyenDTO>> LayTaiNguyenChiTietAsync(int taiNguyenId)
        {
            var x = await _context.TaiNguyens
                .Include(t => t.LoaiTaiNguyen)
                .Include(t => t.LichTaiNguyens)
                .FirstOrDefaultAsync(t => t.TaiNguyenId == taiNguyenId);
                
            if (x == null)
                return ServiceResponse<TaiNguyenDTO>.LoiResponse("Khong tim thay tai nguyen");
                
            var dto = new TaiNguyenDTO
            {
                TaiNguyenId = x.TaiNguyenId,
                TenTaiNguyen = x.TenTaiNguyen,
                MoTa = x.MoTa,
                ViTri = x.ViTri,
                SucChua = x.SucChua,
                AnhMinhHoa = x.AnhMinhHoa,
                KhaDung = x.KhaDung,
                DangBaoTri = x.DangBaoTri,
                GhiChuBaoTri = x.GhiChuBaoTri,
                NgayTao = x.NgayTao,
                NgayCapNhat = x.NgayCapNhat,
                LoaiTaiNguyenId = x.LoaiTaiNguyenId,
                TenLoaiTaiNguyen = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.TenLoai : string.Empty,
                IconLoai = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.Icon : null,
                MoTaLoai = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.MoTa : null
            };
            return ServiceResponse<TaiNguyenDTO>.ThanhCongResponse(dto);
        }

        // Lay lich su dat cho cua tai nguyen
        public async Task<ServiceResponse<List<LichTaiNguyenDTO>>> LayLichSuDatChoAsync(int taiNguyenId, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = _context.LichTaiNguyens
                .Include(l => l.NguoiDung)
                .Include(l => l.NguoiDuyet)
                .Where(l => l.TaiNguyenId == taiNguyenId);

            if (tuNgay.HasValue)
                query = query.Where(l => l.ThoiGianBatDau >= tuNgay.Value);
            if (denNgay.HasValue)
                query = query.Where(l => l.ThoiGianBatDau <= denNgay.Value);

            var list = await query
                .OrderByDescending(l => l.NgayTao)
                .Take(50) // Giới hạn 50 bản ghi gần nhất
                .Select(l => new LichTaiNguyenDTO
                {
                    LichTaiNguyenId = l.LichTaiNguyenId,
                    HoTenNguoiDat = l.NguoiDung.HoTen,
                    EmailNguoiDat = l.NguoiDung.Email,
                    ThoiGianBatDau = l.ThoiGianBatDau,
                    ThoiGianKetThuc = l.ThoiGianKetThuc,
                    MucDichSuDung = l.MucDichSuDung,
                    GhiChu = l.GhiChu,
                    TrangThaiDatCho = l.TrangThaiDatCho,
                    NgayTao = l.NgayTao,
                    HoTenNguoiDuyet = l.NguoiDuyet != null ? l.NguoiDuyet.HoTen : null,
                    NgayDuyet = l.NgayDuyet,
                    LyDoTuChoi = l.LyDoTuChoi
                })
                .ToListAsync();

            return ServiceResponse<List<LichTaiNguyenDTO>>.ThanhCongResponse(list);
        }

        // Lay thong ke tai nguyen
        public async Task<ServiceResponse<Dictionary<string, object>>> LayThongKeTaiNguyenAsync(int taiNguyenId)
        {
            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(6);

            var tongLuotDat = await _context.LichTaiNguyens
                .Where(l => l.TaiNguyenId == taiNguyenId)
                .CountAsync();

            var luotDatHomNay = await _context.LichTaiNguyens
                .Where(l => l.TaiNguyenId == taiNguyenId && l.ThoiGianBatDau.Date == today)
                .CountAsync();

            var luotDatTuanNay = await _context.LichTaiNguyens
                .Where(l => l.TaiNguyenId == taiNguyenId && l.ThoiGianBatDau >= startOfWeek && l.ThoiGianBatDau <= endOfWeek)
                .CountAsync();

            // Tính tỷ lệ sử dụng (số ngày có đặt chỗ / tổng số ngày trong tháng)
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            var ngayCoDatCho = await _context.LichTaiNguyens
                .Where(l => l.TaiNguyenId == taiNguyenId && l.ThoiGianBatDau >= startOfMonth && l.ThoiGianBatDau <= endOfMonth)
                .Select(l => l.ThoiGianBatDau.Date)
                .Distinct()
                .CountAsync();

            var tongSoNgay = endOfMonth.Day;
            var tyLeSuDung = tongSoNgay > 0 ? Math.Round((double)ngayCoDatCho / tongSoNgay * 100, 1) : 0;

            var thongKe = new Dictionary<string, object>
            {
                ["tongLuotDat"] = tongLuotDat,
                ["luotDatHomNay"] = luotDatHomNay,
                ["luotDatTuanNay"] = luotDatTuanNay,
                ["tyLeSuDung"] = $"{tyLeSuDung}%"
            };

            return ServiceResponse<Dictionary<string, object>>.ThanhCongResponse(thongKe);
        }

        // Lay lich dat cua tai nguyen
        public async Task<ServiceResponse<List<dynamic>>> LayLichDatCuaTaiNguyenAsync(int taiNguyenId)
        {
            var today = DateTime.Today;
            var lichDat = await _context.LichTaiNguyens
                .Include(l => l.NguoiDung)
                .Where(l => l.TaiNguyenId == taiNguyenId && l.ThoiGianBatDau >= today)
                .OrderBy(l => l.ThoiGianBatDau)
                .Take(20)
                .Select(l => new
                {
                    l.ThoiGianBatDau,
                    l.ThoiGianKetThuc,
                    l.TrangThaiDatCho,
                    NguoiDat = l.NguoiDung.HoTen,
                    l.MucDichSuDung
                })
                .ToListAsync();

            return ServiceResponse<List<dynamic>>.ThanhCongResponse(lichDat.Cast<dynamic>().ToList());
        }

        // Them moi tai nguyen
        public async Task<ServiceResponse<TaiNguyenDTO>> ThemTaiNguyenAsync(TaiNguyenCreateDTO createDTO)
        {
            var loai = await _context.LoaiTaiNguyens.FindAsync(createDTO.LoaiTaiNguyenId);
            if (loai == null)
                return ServiceResponse<TaiNguyenDTO>.LoiResponse("Loai tai nguyen khong ton tai");
            var entity = new TaiNguyen
            {
                TenTaiNguyen = createDTO.TenTaiNguyen,
                MoTa = createDTO.MoTa,
                ViTri = createDTO.ViTri,
                SucChua = createDTO.SucChua,
                AnhMinhHoa = createDTO.AnhMinhHoa,
                KhaDung = true,
                DangBaoTri = false,
                LoaiTaiNguyenId = createDTO.LoaiTaiNguyenId,
                NgayTao = DateTime.Now
            };
            _context.TaiNguyens.Add(entity);
            await _context.SaveChangesAsync();
            return await LayTaiNguyenTheoIdAsync(entity.TaiNguyenId);
        }

        // Cap nhat tai nguyen
        public async Task<ServiceResponse<TaiNguyenDTO>> CapNhatTaiNguyenAsync(int taiNguyenId, TaiNguyenUpdateDTO updateDTO)
        {
            var entity = await _context.TaiNguyens.FindAsync(taiNguyenId);
            if (entity == null)
                return ServiceResponse<TaiNguyenDTO>.LoiResponse("Khong tim thay tai nguyen");
            entity.TenTaiNguyen = updateDTO.TenTaiNguyen;
            entity.MoTa = updateDTO.MoTa;
            entity.ViTri = updateDTO.ViTri;
            entity.SucChua = updateDTO.SucChua;
            entity.AnhMinhHoa = updateDTO.AnhMinhHoa;
            entity.KhaDung = updateDTO.KhaDung;
            entity.DangBaoTri = updateDTO.DangBaoTri;
            entity.GhiChuBaoTri = updateDTO.GhiChuBaoTri;
            entity.LoaiTaiNguyenId = updateDTO.LoaiTaiNguyenId;
            entity.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();
            return await LayTaiNguyenTheoIdAsync(entity.TaiNguyenId);
        }

        // Xoa tai nguyen
        public async Task<ServiceResponse<bool>> XoaTaiNguyenAsync(int taiNguyenId)
        {
            var entity = await _context.TaiNguyens.FindAsync(taiNguyenId);
            if (entity == null)
                return ServiceResponse<bool>.LoiResponse("Khong tim thay tai nguyen");
            _context.TaiNguyens.Remove(entity);
            await _context.SaveChangesAsync();
            return ServiceResponse<bool>.ThanhCongResponse(true, "Xoa thanh cong");
        }

        // Lay danh sach loai tai nguyen
        public async Task<ServiceResponse<List<LoaiTaiNguyenDTO>>> LayDanhSachLoaiTaiNguyenAsync()
        {
            var list = await _context.LoaiTaiNguyens.Select(x => new LoaiTaiNguyenDTO
            {
                LoaiTaiNguyenId = x.LoaiTaiNguyenId,
                TenLoai = x.TenLoai,
                MoTa = x.MoTa,
                Icon = x.Icon,
                TrangThaiHoatDong = x.TrangThaiHoatDong
            }).ToListAsync();
            return ServiceResponse<List<LoaiTaiNguyenDTO>>.ThanhCongResponse(list);
        }

        public async Task<ServiceResponse<List<TaiNguyenDTO>>> LayTaiNguyenPhoBienAsync()
        {
            // Lấy 5 tài nguyên có nhiều lượt đặt nhất
            var list = await _context.TaiNguyens
                .Include(x => x.LoaiTaiNguyen)
                .OrderByDescending(x => x.LichTaiNguyens.Count())
                .Take(5)
                .Select(x => new TaiNguyenDTO
                {
                    TaiNguyenId = x.TaiNguyenId,
                    TenTaiNguyen = x.TenTaiNguyen,
                    MoTa = x.MoTa,
                    ViTri = x.ViTri,
                    SucChua = x.SucChua,
                    AnhMinhHoa = x.AnhMinhHoa,
                    KhaDung = x.KhaDung,
                    DangBaoTri = x.DangBaoTri,
                    GhiChuBaoTri = x.GhiChuBaoTri,
                    NgayTao = x.NgayTao,
                    NgayCapNhat = x.NgayCapNhat,
                    LoaiTaiNguyenId = x.LoaiTaiNguyenId,
                    TenLoaiTaiNguyen = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.TenLoai : string.Empty,
                    IconLoai = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.Icon : null,
                    MoTaLoai = x.LoaiTaiNguyen != null ? x.LoaiTaiNguyen.MoTa : null
                }).ToListAsync();
            return ServiceResponse<List<TaiNguyenDTO>>.ThanhCongResponse(list);
        }

        // Thống kê tổng quan
        public async Task<int> DemTongTaiNguyenAsync()
        {
            try
            {
                return await _context.TaiNguyens.CountAsync();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<int> DemTaiNguyenKhaDungAsync()
        {
            try
            {
                return await _context.TaiNguyens
                    .CountAsync(t => t.KhaDung && !t.DangBaoTri);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<double> TinhTyLeKhaDungAsync()
        {
            try
            {
                var tongTaiNguyen = await _context.TaiNguyens.CountAsync();
                if (tongTaiNguyen == 0) return 0.0;

                var taiNguyenKhaDung = await _context.TaiNguyens
                    .CountAsync(t => t.KhaDung && !t.DangBaoTri);

                return Math.Round((double)taiNguyenKhaDung / tongTaiNguyen * 100, 2);
            }
            catch (Exception)
            {
                return 0.0;
            }
        }

        public async Task<int> DemTaiNguyenTheoLoaiAsync(int loaiTaiNguyenId)
        {
            try
            {
                return await _context.TaiNguyens
                    .CountAsync(t => t.LoaiTaiNguyenId == loaiTaiNguyenId);
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
} 