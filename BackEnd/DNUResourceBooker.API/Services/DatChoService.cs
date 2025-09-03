using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DNUResourceBooker.API.Services
{
    public class DatChoService : IDatChoService
    {
        private readonly DNUContext _context;
        private readonly ILogger<DatChoService> _logger;

        public DatChoService(DNUContext context, ILogger<DatChoService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> DemDatChoHomNayAsync()
        {
            try
            {
                var today = DateTime.Today;
                return await _context.LichTaiNguyens
                    .Where(d => d.ThoiGianBatDau.Date == today)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi đếm đặt chỗ hôm nay");
                return 0;
            }
        }

        public async Task<int> DemDatChoChoDuyetAsync()
        {
            try
            {
                return await _context.LichTaiNguyens
                    .Where(d => d.TrangThaiDatCho == "Pending")
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi đếm đặt chỗ chờ duyệt");
                return 0;
            }
        }

        public async Task<double> TinhTyLeSuDungAsync()
        {
            try
            {
                var today = DateTime.Today;
                var totalBookings = await _context.LichTaiNguyens
                    .Where(d => d.ThoiGianBatDau.Date == today && d.TrangThaiDatCho == "Approved")
                    .CountAsync();
                
                var totalResources = await _context.Set<TaiNguyen>()
                    .Where(t => t.KhaDung && !t.DangBaoTri)
                    .CountAsync();

                if (totalResources == 0) return 0;
                return Math.Round((double)totalBookings / totalResources * 100, 2);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tính tỷ lệ sử dụng");
                return 0;
            }
        }

        public async Task<ServiceResponse<List<DatChoDTO>>> LayDanhSachDatChoAsync(DatChoSearchDTO searchDTO)
        {
            try
            {
                var query = _context.LichTaiNguyens
                    .Include(d => d.NguoiDung)
                    .Include(d => d.TaiNguyen)
                    .ThenInclude(t => t.LoaiTaiNguyen)
                    .AsQueryable();

                // Áp dụng bộ lọc
                if (!string.IsNullOrEmpty(searchDTO.SearchTerm))
                {
                    query = query.Where(d => 
                        d.NguoiDung.HoTen.Contains(searchDTO.SearchTerm) ||
                        d.TaiNguyen.TenTaiNguyen.Contains(searchDTO.SearchTerm));
                }

                if (searchDTO.NguoiDungId.HasValue)
                {
                    query = query.Where(d => d.NguoiDungId == searchDTO.NguoiDungId.Value);
                }

                if (searchDTO.TaiNguyenId.HasValue)
                {
                    query = query.Where(d => d.TaiNguyenId == searchDTO.TaiNguyenId.Value);
                }

                if (!string.IsNullOrEmpty(searchDTO.TrangThai))
                {
                    query = query.Where(d => d.TrangThaiDatCho == searchDTO.TrangThai);
                }

                if (searchDTO.FromDate.HasValue)
                {
                    query = query.Where(d => d.ThoiGianBatDau >= searchDTO.FromDate.Value);
                }

                if (searchDTO.ToDate.HasValue)
                {
                    query = query.Where(d => d.ThoiGianBatDau <= searchDTO.ToDate.Value);
                }

                // Sắp xếp và phân trang
                var totalCount = await query.CountAsync();
                var datCho = await query
                    .OrderByDescending(d => d.NgayTao)
                    .Skip((searchDTO.Page - 1) * searchDTO.PageSize)
                    .Take(searchDTO.PageSize)
                    .Select(d => new DatChoDTO
                    {
                        DatChoId = d.LichTaiNguyenId,
                        NguoiDungId = d.NguoiDungId,
                        TaiNguyenId = d.TaiNguyenId,
                        ThoiGianBatDau = d.ThoiGianBatDau,
                        ThoiGianKetThuc = d.ThoiGianKetThuc,
                        TrangThaiDatCho = d.TrangThaiDatCho,
                        LyDoTuChoi = d.LyDoTuChoi,
                        NgayTao = d.NgayTao,
                        NgayCapNhat = d.NgayCapNhat,
                        NguoiDung = new NguoiDungDTO
                        {
                            NguoiDungId = d.NguoiDung.NguoiDungId,
                            HoTen = d.NguoiDung.HoTen,
                            Email = d.NguoiDung.Email,
                            MaSinhVien = d.NguoiDung.MaSinhVien
                        },
                        TaiNguyen = new TaiNguyenDTO
                        {
                            TaiNguyenId = d.TaiNguyen.TaiNguyenId,
                            TenTaiNguyen = d.TaiNguyen.TenTaiNguyen,
                            ViTri = d.TaiNguyen.ViTri,
                            TenLoaiTaiNguyen = d.TaiNguyen.LoaiTaiNguyen.TenLoai
                        }
                    })
                    .ToListAsync();

                return ServiceResponse<List<DatChoDTO>>.ThanhCongResponse(datCho, $"Lấy danh sách đặt chỗ thành công. Tổng: {totalCount} lượt");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách đặt chỗ");
                return ServiceResponse<List<DatChoDTO>>.LoiResponse("Lỗi khi lấy danh sách đặt chỗ");
            }
        }

        public async Task<ServiceResponse<DatChoDTO>> DuyetDatChoAsync(int datChoId)
        {
            try
            {
                var datCho = await _context.LichTaiNguyens
                    .Include(d => d.NguoiDung)
                    .Include(d => d.TaiNguyen)
                    .ThenInclude(t => t.LoaiTaiNguyen)
                    .FirstOrDefaultAsync(d => d.LichTaiNguyenId == datChoId);

                if (datCho == null)
                {
                    return ServiceResponse<DatChoDTO>.LoiResponse("Không tìm thấy đặt chỗ");
                }

                datCho.TrangThaiDatCho = "Approved";
                datCho.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                var result = new DatChoDTO
                {
                    DatChoId = datCho.LichTaiNguyenId,
                    NguoiDungId = datCho.NguoiDungId,
                    TaiNguyenId = datCho.TaiNguyenId,
                    ThoiGianBatDau = datCho.ThoiGianBatDau,
                    ThoiGianKetThuc = datCho.ThoiGianKetThuc,
                    TrangThaiDatCho = datCho.TrangThaiDatCho,
                    NgayTao = datCho.NgayTao,
                    NgayCapNhat = datCho.NgayCapNhat,
                    NguoiDung = new NguoiDungDTO
                    {
                        NguoiDungId = datCho.NguoiDung.NguoiDungId,
                        HoTen = datCho.NguoiDung.HoTen,
                        Email = datCho.NguoiDung.Email
                    },
                    TaiNguyen = new TaiNguyenDTO
                    {
                        TaiNguyenId = datCho.TaiNguyen.TaiNguyenId,
                        TenTaiNguyen = datCho.TaiNguyen.TenTaiNguyen,
                        ViTri = datCho.TaiNguyen.ViTri
                    }
                };

                return ServiceResponse<DatChoDTO>.ThanhCongResponse(result, "Phê duyệt đặt chỗ thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi phê duyệt đặt chỗ {DatChoId}", datChoId);
                return ServiceResponse<DatChoDTO>.LoiResponse("Lỗi khi phê duyệt đặt chỗ");
            }
        }

        public async Task<ServiceResponse<DatChoDTO>> TuChoiDatChoAsync(int datChoId, TuChoiDatChoDTO dto)
        {
            try
            {
                var datCho = await _context.LichTaiNguyens
                    .Include(d => d.NguoiDung)
                    .Include(d => d.TaiNguyen)
                    .ThenInclude(t => t.LoaiTaiNguyen)
                    .FirstOrDefaultAsync(d => d.LichTaiNguyenId == datChoId);

                if (datCho == null)
                {
                    return ServiceResponse<DatChoDTO>.LoiResponse("Không tìm thấy đặt chỗ");
                }

                datCho.TrangThaiDatCho = "Rejected";
                datCho.LyDoTuChoi = dto.LyDoTuChoi;
                datCho.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                var result = new DatChoDTO
                {
                    DatChoId = datCho.LichTaiNguyenId,
                    NguoiDungId = datCho.NguoiDungId,
                    TaiNguyenId = datCho.TaiNguyenId,
                    ThoiGianBatDau = datCho.ThoiGianBatDau,
                    ThoiGianKetThuc = datCho.ThoiGianKetThuc,
                    TrangThaiDatCho = datCho.TrangThaiDatCho,
                    LyDoTuChoi = datCho.LyDoTuChoi,
                    NgayTao = datCho.NgayTao,
                    NgayCapNhat = datCho.NgayCapNhat,
                    NguoiDung = new NguoiDungDTO
                    {
                        NguoiDungId = datCho.NguoiDung.NguoiDungId,
                        HoTen = datCho.NguoiDung.HoTen,
                        Email = datCho.NguoiDung.Email
                    },
                    TaiNguyen = new TaiNguyenDTO
                    {
                        TaiNguyenId = datCho.TaiNguyen.TaiNguyenId,
                        TenTaiNguyen = datCho.TaiNguyen.TenTaiNguyen,
                        ViTri = datCho.TaiNguyen.ViTri
                    }
                };

                return ServiceResponse<DatChoDTO>.ThanhCongResponse(result, "Từ chối đặt chỗ thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi từ chối đặt chỗ {DatChoId}", datChoId);
                return ServiceResponse<DatChoDTO>.LoiResponse("Lỗi khi từ chối đặt chỗ");
            }
        }

        public async Task<ServiceResponse<object>> LayThongKeDatChoAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var stats = await _context.LichTaiNguyens
                    .Where(d => d.ThoiGianBatDau >= fromDate && d.ThoiGianBatDau <= toDate)
                    .GroupBy(d => d.TrangThaiDatCho)
                    .Select(g => new
                    {
                        TrangThai = g.Key,
                        SoLuong = g.Count()
                    })
                    .ToListAsync();

                var totalBookings = await _context.LichTaiNguyens
                    .Where(d => d.ThoiGianBatDau >= fromDate && d.ThoiGianBatDau <= toDate)
                    .CountAsync();

                var result = new
                {
                    TotalBookings = totalBookings,
                    StatusStats = stats,
                    FromDate = fromDate,
                    ToDate = toDate
                };

                return ServiceResponse<object>.ThanhCongResponse(result, "Lấy thống kê đặt chỗ thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê đặt chỗ");
                return ServiceResponse<object>.LoiResponse("Lỗi khi lấy thống kê đặt chỗ");
            }
        }

        // Thống kê bổ sung
        public async Task<int> DemDatChoTheoTrangThaiAsync(string trangThai)
        {
            try
            {
                return await _context.LichTaiNguyens
                    .CountAsync(d => d.TrangThaiDatCho == trangThai);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<double> TinhTyLeDatChoThanhCongAsync(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var tongDatCho = await _context.LichTaiNguyens
                    .CountAsync(d => d.ThoiGianBatDau >= tuNgay && d.ThoiGianBatDau <= denNgay);

                if (tongDatCho == 0) return 0.0;

                var datChoThanhCong = await _context.LichTaiNguyens
                    .CountAsync(d => d.ThoiGianBatDau >= tuNgay && 
                                   d.ThoiGianBatDau <= denNgay && 
                                   d.TrangThaiDatCho == "Approved");

                return Math.Round((double)datChoThanhCong / tongDatCho * 100, 2);
            }
            catch (Exception)
            {
                return 0.0;
            }
        }

        public async Task<Dictionary<string, int>> LayThongKeDatChoTheoNgayAsync(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var stats = await _context.LichTaiNguyens
                    .Where(d => d.ThoiGianBatDau >= tuNgay && d.ThoiGianBatDau <= denNgay)
                    .GroupBy(d => d.ThoiGianBatDau.Date)
                    .Select(g => new
                    {
                        Ngay = g.Key.ToString("yyyy-MM-dd"),
                        SoLuong = g.Count()
                    })
                    .ToListAsync();

                return stats.ToDictionary(s => s.Ngay, s => s.SoLuong);
            }
            catch (Exception)
            {
                return new Dictionary<string, int>();
            }
        }
    }
}