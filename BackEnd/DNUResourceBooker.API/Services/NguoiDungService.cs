using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using System.Security.Cryptography;
using System.Text;

namespace DNUResourceBooker.API.Services
{
    public class NguoiDungService : INguoiDungService
    {
        private readonly DNUContext _context;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;

        public NguoiDungService(DNUContext context, IJwtService jwtService, IEmailService emailService)
        {
            _context = context;
            _jwtService = jwtService;
            _emailService = emailService;
        }

        public async Task<ServiceResponse<string>> DangKyAsync(RegisterDTO registerDTO)
        {
            try
            {
                // Kiem tra email da ton tai chua
                var nguoiDungTonTai = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.Email == registerDTO.Email);
                
                if (nguoiDungTonTai != null)
                {
                    return ServiceResponse<string>.LoiResponse("Email da duoc su dung");
                }

                // Tao ma xac thuc email
                var maXacThuc = TaoMaXacThuc();

                // Tao nguoi dung moi
                var nguoiDungMoi = new NguoiDung
                {
                    Email = registerDTO.Email,
                    MatKhauHash = BCrypt.Net.BCrypt.HashPassword(registerDTO.MatKhau),
                    HoTen = registerDTO.HoTen,
                    SoDienThoai = registerDTO.SoDienThoai,
                    DiaChi = registerDTO.DiaChi,
                    MaSinhVien = registerDTO.MaSinhVien,
                    Khoa = registerDTO.Khoa,
                    VaiTroId = 2, // Mac dinh la User
                    DaXacThucEmail = false,
                    MaXacThucEmail = maXacThuc,
                    NgayTao = DateTime.Now
                };

                _context.NguoiDungs.Add(nguoiDungMoi);
                await _context.SaveChangesAsync();

                // Gui email xac thuc
                await _emailService.GuiEmailXacThucAsync(registerDTO.Email, maXacThuc, registerDTO.HoTen);

                return ServiceResponse<string>.ThanhCongResponse("Dang ky thanh cong. Vui long kiem tra email de xac thuc tai khoan.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<string>.LoiResponse($"Loi khi dang ky: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<string>> DangNhapAsync(LoginDTO loginDTO)
        {
            try
            {
                Console.WriteLine($"[NguoiDungService] Đang kiểm tra đăng nhập cho email: {loginDTO.Email}");
                var nguoiDung = await _context.NguoiDungs
                    .Include(u => u.VaiTro)
                    .FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

                if (nguoiDung == null)
                {
                    Console.WriteLine("[NguoiDungService] Không tìm thấy người dùng với email này.");
                    return ServiceResponse<string>.LoiResponse("Email hoac mat khau khong dung");
                }

                if (!BCrypt.Net.BCrypt.Verify(loginDTO.MatKhau, nguoiDung.MatKhauHash))
                {
                    Console.WriteLine("[NguoiDungService] Mật khẩu không đúng.");
                    return ServiceResponse<string>.LoiResponse("Email hoac mat khau khong dung");
                }

                if (!nguoiDung.TrangThaiHoatDong)
                {
                    Console.WriteLine("[NguoiDungService] Tài khoản đã bị khóa.");
                    return ServiceResponse<string>.LoiResponse("Tai khoan da bi khoa");
                }

                var token = _jwtService.TaoJwtToken(nguoiDung);
                Console.WriteLine($"[NguoiDungService] Đăng nhập thành công, sinh token: {token.Substring(0, 20)}...");
                return ServiceResponse<string>.ThanhCongResponse(token, "Dang nhap thanh cong");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NguoiDungService] Lỗi khi đăng nhập: {ex.Message}\n{ex.StackTrace}");
                return ServiceResponse<string>.LoiResponse($"Loi khi dang nhap: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<NguoiDungDTO>> LayThongTinNguoiDungAsync(int nguoiDungId)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .Include(u => u.VaiTro)
                    .FirstOrDefaultAsync(u => u.NguoiDungId == nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<NguoiDungDTO>.LoiResponse("Khong tim thay nguoi dung");
                }

                var nguoiDungDTO = new NguoiDungDTO
                {
                    NguoiDungId = nguoiDung.NguoiDungId,
                    Email = nguoiDung.Email,
                    HoTen = nguoiDung.HoTen,
                    SoDienThoai = nguoiDung.SoDienThoai,
                    DiaChi = nguoiDung.DiaChi,
                    MaSinhVien = nguoiDung.MaSinhVien,
                    Khoa = nguoiDung.Khoa,
                    DaXacThucEmail = nguoiDung.DaXacThucEmail,
                    NgayTao = nguoiDung.NgayTao,
                    TenVaiTro = nguoiDung.VaiTro.TenVaiTro
                };

                return ServiceResponse<NguoiDungDTO>.ThanhCongResponse(nguoiDungDTO);
            }
            catch (Exception ex)
            {
                return ServiceResponse<NguoiDungDTO>.LoiResponse($"Loi khi lay thong tin nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<NguoiDungDTO>> CapNhatThongTinAsync(int nguoiDungId, NguoiDungUpdateDTO updateDTO)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .Include(u => u.VaiTro)
                    .FirstOrDefaultAsync(u => u.NguoiDungId == nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<NguoiDungDTO>.LoiResponse("Khong tim thay nguoi dung");
                }

                // Cap nhat thong tin
                nguoiDung.HoTen = updateDTO.HoTen;
                nguoiDung.SoDienThoai = updateDTO.SoDienThoai;
                nguoiDung.DiaChi = updateDTO.DiaChi;
                nguoiDung.MaSinhVien = updateDTO.MaSinhVien;
                nguoiDung.Khoa = updateDTO.Khoa;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                var nguoiDungDTO = new NguoiDungDTO
                {
                    NguoiDungId = nguoiDung.NguoiDungId,
                    Email = nguoiDung.Email,
                    HoTen = nguoiDung.HoTen,
                    SoDienThoai = nguoiDung.SoDienThoai,
                    DiaChi = nguoiDung.DiaChi,
                    MaSinhVien = nguoiDung.MaSinhVien,
                    Khoa = nguoiDung.Khoa,
                    DaXacThucEmail = nguoiDung.DaXacThucEmail,
                    NgayTao = nguoiDung.NgayTao,
                    TenVaiTro = nguoiDung.VaiTro.TenVaiTro
                };

                return ServiceResponse<NguoiDungDTO>.ThanhCongResponse(nguoiDungDTO, "Cap nhat thong tin thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<NguoiDungDTO>.LoiResponse($"Loi khi cap nhat thong tin: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DoiMatKhauAsync(int nguoiDungId, DoiMatKhauDTO doiMatKhauDTO)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.NguoiDungId == nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Khong tim thay nguoi dung");
                }

                // Kiem tra mat khau cu
                if (!BCrypt.Net.BCrypt.Verify(doiMatKhauDTO.MatKhauCu, nguoiDung.MatKhauHash))
                {
                    return ServiceResponse<bool>.LoiResponse("Mat khau cu khong dung");
                }

                // Cap nhat mat khau moi
                nguoiDung.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(doiMatKhauDTO.MatKhauMoi);
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Doi mat khau thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi doi mat khau: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> GuiEmailXacThucAsync(string email)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Email khong ton tai");
                }

                if (nguoiDung.DaXacThucEmail)
                {
                    return ServiceResponse<bool>.LoiResponse("Email da duoc xac thuc");
                }

                // Tao ma xac thuc moi
                var maXacThuc = TaoMaXacThuc();
                nguoiDung.MaXacThucEmail = maXacThuc;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                // Gui email xac thuc
                await _emailService.GuiEmailXacThucAsync(email, maXacThuc, nguoiDung.HoTen);

                return ServiceResponse<bool>.ThanhCongResponse(true, "Da gui email xac thuc");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi gui email xac thuc: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> XacThucEmailAsync(string email, string maXacThuc)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Email khong ton tai");
                }

                if (nguoiDung.DaXacThucEmail)
                {
                    return ServiceResponse<bool>.LoiResponse("Email da duoc xac thuc");
                }

                if (nguoiDung.MaXacThucEmail != maXacThuc)
                {
                    return ServiceResponse<bool>.LoiResponse("Ma xac thuc khong dung");
                }

                // Xac thuc email
                nguoiDung.DaXacThucEmail = true;
                nguoiDung.ThoiGianXacThucEmail = DateTime.Now;
                nguoiDung.MaXacThucEmail = null;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Xac thuc email thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi xac thuc email: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> GuiEmailQuenMatKhauAsync(string email)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Email khong ton tai");
                }

                // Tao ma xac thuc cho quen mat khau
                var maXacThuc = TaoMaXacThuc();
                nguoiDung.MaXacThucEmail = maXacThuc;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                // Gui email quen mat khau
                await _emailService.GuiEmailQuenMatKhauAsync(email, maXacThuc, nguoiDung.HoTen);

                return ServiceResponse<bool>.ThanhCongResponse(true, "Da gui email dat lai mat khau");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi gui email quen mat khau: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DatLaiMatKhauAsync(string email, string maXacThuc, string matKhauMoi)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Email khong ton tai");
                }

                if (nguoiDung.MaXacThucEmail != maXacThuc)
                {
                    return ServiceResponse<bool>.LoiResponse("Ma xac thuc khong dung");
                }

                // Dat lai mat khau
                nguoiDung.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
                nguoiDung.MaXacThucEmail = null;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Dat lai mat khau thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi dat lai mat khau: {ex.Message}");
            }
        }

        private string TaoMaXacThuc()
        {
            // Tao ma xac thuc 6 so
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        // Admin User Management methods
        public async Task<ServiceResponse<NguoiDungListDTO>> LayDanhSachNguoiDungAsync(NguoiDungSearchDTO searchDTO)
        {
            try
            {
                var query = _context.NguoiDungs
                    .Include(u => u.VaiTro)
                    .AsQueryable();

                // Apply search filters
                if (!string.IsNullOrEmpty(searchDTO.SearchTerm))
                {
                    query = query.Where(u => 
                        u.HoTen.Contains(searchDTO.SearchTerm) ||
                        u.Email.Contains(searchDTO.SearchTerm) ||
                        (u.MaSinhVien != null && u.MaSinhVien.Contains(searchDTO.SearchTerm)) ||
                        (u.Khoa != null && u.Khoa.Contains(searchDTO.SearchTerm)));
                }

                if (searchDTO.VaiTroId.HasValue)
                {
                    query = query.Where(u => u.VaiTroId == searchDTO.VaiTroId.Value);
                }

                if (searchDTO.TrangThaiHoatDong.HasValue)
                {
                    query = query.Where(u => u.TrangThaiHoatDong == searchDTO.TrangThaiHoatDong.Value);
                }

                if (searchDTO.DaXacThucEmail.HasValue)
                {
                    query = query.Where(u => u.DaXacThucEmail == searchDTO.DaXacThucEmail.Value);
                }

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var nguoiDungs = await query
                    .OrderByDescending(u => u.NgayTao)
                    .Skip((searchDTO.Page - 1) * searchDTO.PageSize)
                    .Take(searchDTO.PageSize)
                    .Select(u => new NguoiDungDTO
                    {
                        NguoiDungId = u.NguoiDungId,
                        Email = u.Email,
                        HoTen = u.HoTen,
                        SoDienThoai = u.SoDienThoai,
                        DiaChi = u.DiaChi,
                        MaSinhVien = u.MaSinhVien,
                        Khoa = u.Khoa,
                        DaXacThucEmail = u.DaXacThucEmail,
                        NgayTao = u.NgayTao,
                        TenVaiTro = u.VaiTro.TenVaiTro
                    })
                    .ToListAsync();

                var result = new NguoiDungListDTO
                {
                    NguoiDungs = nguoiDungs,
                    TotalCount = totalCount,
                    Page = searchDTO.Page,
                    PageSize = searchDTO.PageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / searchDTO.PageSize)
                };

                return ServiceResponse<NguoiDungListDTO>.ThanhCongResponse(result);
            }
            catch (Exception ex)
            {
                return ServiceResponse<NguoiDungListDTO>.LoiResponse($"Loi khi lay danh sach nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<NguoiDungDTO>> TaoNguoiDungAsync(NguoiDungCreateDTO createDTO)
        {
            try
            {
                // Kiem tra email da ton tai
                if (await _context.NguoiDungs.AnyAsync(u => u.Email == createDTO.Email))
                {
                    return ServiceResponse<NguoiDungDTO>.LoiResponse("Email da ton tai");
                }

                // Kiem tra vai tro ton tai
                var vaiTro = await _context.VaiTros.FindAsync(createDTO.VaiTroId);
                if (vaiTro == null)
                {
                    return ServiceResponse<NguoiDungDTO>.LoiResponse("Vai tro khong ton tai");
                }

                var nguoiDung = new NguoiDung
                {
                    Email = createDTO.Email,
                    MatKhauHash = BCrypt.Net.BCrypt.HashPassword(createDTO.MatKhau),
                    HoTen = createDTO.HoTen,
                    SoDienThoai = createDTO.SoDienThoai,
                    DiaChi = createDTO.DiaChi,
                    MaSinhVien = createDTO.MaSinhVien,
                    Khoa = createDTO.Khoa,
                    VaiTroId = createDTO.VaiTroId,
                    DaXacThucEmail = !createDTO.GuiEmailXacThuc, // Neu khong gui email xac thuc thi mac dinh da xac thuc
                    TrangThaiHoatDong = true,
                    NgayTao = DateTime.Now
                };

                _context.NguoiDungs.Add(nguoiDung);
                await _context.SaveChangesAsync();

                // Gui email xac thuc neu can
                if (createDTO.GuiEmailXacThuc)
                {
                    var maXacThuc = TaoMaXacThuc();
                    nguoiDung.MaXacThucEmail = maXacThuc;
                    await _context.SaveChangesAsync();
                    await _emailService.GuiEmailXacThucAsync(createDTO.Email, maXacThuc, createDTO.HoTen);
                }

                var nguoiDungDTO = new NguoiDungDTO
                {
                    NguoiDungId = nguoiDung.NguoiDungId,
                    Email = nguoiDung.Email,
                    HoTen = nguoiDung.HoTen,
                    SoDienThoai = nguoiDung.SoDienThoai,
                    DiaChi = nguoiDung.DiaChi,
                    MaSinhVien = nguoiDung.MaSinhVien,
                    Khoa = nguoiDung.Khoa,
                    DaXacThucEmail = nguoiDung.DaXacThucEmail,
                    NgayTao = nguoiDung.NgayTao,
                    TenVaiTro = vaiTro.TenVaiTro
                };

                return ServiceResponse<NguoiDungDTO>.ThanhCongResponse(nguoiDungDTO, "Tao nguoi dung thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<NguoiDungDTO>.LoiResponse($"Loi khi tao nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<NguoiDungDTO>> CapNhatNguoiDungAsync(int nguoiDungId, NguoiDungAdminUpdateDTO updateDTO)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .Include(u => u.VaiTro)
                    .FirstOrDefaultAsync(u => u.NguoiDungId == nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<NguoiDungDTO>.LoiResponse("Khong tim thay nguoi dung");
                }

                // Kiem tra vai tro ton tai
                var vaiTro = await _context.VaiTros.FindAsync(updateDTO.VaiTroId);
                if (vaiTro == null)
                {
                    return ServiceResponse<NguoiDungDTO>.LoiResponse("Vai tro khong ton tai");
                }

                // Cap nhat thong tin
                nguoiDung.HoTen = updateDTO.HoTen;
                nguoiDung.SoDienThoai = updateDTO.SoDienThoai;
                nguoiDung.DiaChi = updateDTO.DiaChi;
                nguoiDung.MaSinhVien = updateDTO.MaSinhVien;
                nguoiDung.Khoa = updateDTO.Khoa;
                nguoiDung.VaiTroId = updateDTO.VaiTroId;
                nguoiDung.TrangThaiHoatDong = updateDTO.TrangThaiHoatDong;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                var nguoiDungDTO = new NguoiDungDTO
                {
                    NguoiDungId = nguoiDung.NguoiDungId,
                    Email = nguoiDung.Email,
                    HoTen = nguoiDung.HoTen,
                    SoDienThoai = nguoiDung.SoDienThoai,
                    DiaChi = nguoiDung.DiaChi,
                    MaSinhVien = nguoiDung.MaSinhVien,
                    Khoa = nguoiDung.Khoa,
                    DaXacThucEmail = nguoiDung.DaXacThucEmail,
                    NgayTao = nguoiDung.NgayTao,
                    TenVaiTro = vaiTro.TenVaiTro
                };

                return ServiceResponse<NguoiDungDTO>.ThanhCongResponse(nguoiDungDTO, "Cap nhat nguoi dung thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<NguoiDungDTO>.LoiResponse($"Loi khi cap nhat nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> XoaNguoiDungAsync(int nguoiDungId)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs
                    .Include(u => u.LichTaiNguyens)
                    .FirstOrDefaultAsync(u => u.NguoiDungId == nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Khong tim thay nguoi dung");
                }

                // Kiem tra xem nguoi dung co lich dat nao khong
                if (nguoiDung.LichTaiNguyens.Any())
                {
                    return ServiceResponse<bool>.LoiResponse("Khong the xoa nguoi dung co lich dat");
                }

                _context.NguoiDungs.Remove(nguoiDung);
                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Xoa nguoi dung thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi xoa nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> KhoaNguoiDungAsync(int nguoiDungId)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs.FindAsync(nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Khong tim thay nguoi dung");
                }

                nguoiDung.TrangThaiHoatDong = false;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Khoa nguoi dung thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi khoa nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> MoKhoaNguoiDungAsync(int nguoiDungId)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs.FindAsync(nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Khong tim thay nguoi dung");
                }

                nguoiDung.TrangThaiHoatDong = true;
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Mo khoa nguoi dung thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi mo khoa nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DatLaiMatKhauNguoiDungAsync(int nguoiDungId, string matKhauMoi)
        {
            try
            {
                var nguoiDung = await _context.NguoiDungs.FindAsync(nguoiDungId);

                if (nguoiDung == null)
                {
                    return ServiceResponse<bool>.LoiResponse("Khong tim thay nguoi dung");
                }

                nguoiDung.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
                nguoiDung.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResponse<bool>.ThanhCongResponse(true, "Dat lai mat khau thanh cong");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.LoiResponse($"Loi khi dat lai mat khau: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<NguoiDungStatsDTO>> LayThongKeNguoiDungAsync()
        {
            try
            {
                var stats = new NguoiDungStatsDTO
                {
                    TotalUsers = await _context.NguoiDungs.CountAsync(),
                    ActiveUsers = await _context.NguoiDungs.CountAsync(u => u.TrangThaiHoatDong),
                    InactiveUsers = await _context.NguoiDungs.CountAsync(u => !u.TrangThaiHoatDong),
                    VerifiedUsers = await _context.NguoiDungs.CountAsync(u => u.DaXacThucEmail),
                    UnverifiedUsers = await _context.NguoiDungs.CountAsync(u => !u.DaXacThucEmail),
                    AdminUsers = await _context.NguoiDungs.CountAsync(u => u.VaiTroId == 1), // Admin role ID = 1
                    RegularUsers = await _context.NguoiDungs.CountAsync(u => u.VaiTroId == 2) // User role ID = 2
                };

                return ServiceResponse<NguoiDungStatsDTO>.ThanhCongResponse(stats);
            }
            catch (Exception ex)
            {
                return ServiceResponse<NguoiDungStatsDTO>.LoiResponse($"Loi khi lay thong ke nguoi dung: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<List<VaiTroDTO>>> LayDanhSachVaiTroAsync()
        {
            try
            {
                var vaiTros = await _context.VaiTros
                    .Select(v => new VaiTroDTO
                    {
                        VaiTroId = v.VaiTroId,
                        TenVaiTro = v.TenVaiTro,
                        MoTa = v.MoTa,
                        SoLuongNguoiDung = v.NguoiDungs.Count
                    })
                    .ToListAsync();

                return ServiceResponse<List<VaiTroDTO>>.ThanhCongResponse(vaiTros);
            }
            catch (Exception ex)
            {
                return ServiceResponse<List<VaiTroDTO>>.LoiResponse($"Loi khi lay danh sach vai tro: {ex.Message}");
            }
        }

        // Thống kê tổng quan
        public async Task<int> DemTongNguoiDungAsync()
        {
            try
            {
                return await _context.NguoiDungs.CountAsync();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<int> DemNguoiDungMoiAsync(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                return await _context.NguoiDungs
                    .CountAsync(u => u.NgayTao >= tuNgay && u.NgayTao <= denNgay);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<int> DemNguoiDungHoatDongAsync()
        {
            try
            {
                return await _context.NguoiDungs
                    .CountAsync(u => u.TrangThaiHoatDong);
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
} 