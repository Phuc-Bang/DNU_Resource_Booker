using DNUResourceBooker.API.Models;
using BCrypt.Net;

namespace DNUResourceBooker.API.Data
{
    public static class SeedData
    {
        public static void Initialize(DNUContext context)
        {
            // Kiem tra xem da co du lieu chua
            if (context.NguoiDungs.Any())
            {
                return; // Da co du lieu, khong can seed nua
            }

            // Tao nguoi dung admin - su dung static values
            var adminUser = new NguoiDung
            {
                Email = "admin@dnu.edu.vn",
                MatKhauHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                HoTen = "Quan Tri Vien",
                SoDienThoai = "0123456789",
                MaSinhVien = "ADMIN001",
                Khoa = "Phong CNTT",
                DaXacThucEmail = true,
                VaiTroId = 1, // Admin
                NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
            };

            // Tao nguoi dung test - su dung static values
            var testUser = new NguoiDung
            {
                Email = "sinhvien@dnu.edu.vn",
                MatKhauHash = BCrypt.Net.BCrypt.HashPassword("SinhVien@123"),
                HoTen = "Nguyen Van A",
                SoDienThoai = "0987654321",
                MaSinhVien = "SV2024001",
                Khoa = "Cong nghe thong tin",
                DaXacThucEmail = true,
                VaiTroId = 2, // User
                NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
            };

            context.NguoiDungs.AddRange(adminUser, testUser);
            context.SaveChanges();

            // Tao tai nguyen mau - su dung static values
            var taiNguyens = new List<TaiNguyen>
            {
                new TaiNguyen
                {
                    TenTaiNguyen = "Phong A1.201",
                    MoTa = "Phong hoc ly thuyet co may chieu, loa am thanh",
                    ViTri = "Toa nha A1, Tang 2",
                    SucChua = 50,
                    AnhMinhHoa = "/images/phong-a1-201.jpg",
                    KhaDung = true,
                    LoaiTaiNguyenId = 1, // Phong hoc
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new TaiNguyen
                {
                    TenTaiNguyen = "Phong Lab CNTT",
                    MoTa = "Phong thuc hanh may tinh, co 30 may tinh",
                    ViTri = "Toa nha B2, Tang 1",
                    SucChua = 30,
                    AnhMinhHoa = "/images/lab-cntt.jpg",
                    KhaDung = true,
                    LoaiTaiNguyenId = 2, // Phong lab
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new TaiNguyen
                {
                    TenTaiNguyen = "Phong hop Hoi dong",
                    MoTa = "Phong hop lon, co may chieu, am thanh",
                    ViTri = "Toa nha hanh chinh, Tang 3",
                    SucChua = 100,
                    AnhMinhHoa = "/images/phong-hop.jpg",
                    KhaDung = true,
                    LoaiTaiNguyenId = 3, // Phong hop
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new TaiNguyen
                {
                    TenTaiNguyen = "May chieu 103",
                    MoTa = "May chieu Epson EB-X05, do phan giai cao",
                    ViTri = "Kho thiet bi, Tang 1",
                    SucChua = null,
                    AnhMinhHoa = "/images/may-chieu-103.jpg",
                    KhaDung = true,
                    LoaiTaiNguyenId = 4, // May chieu
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new TaiNguyen
                {
                    TenTaiNguyen = "Laptop Dell XPS 13",
                    MoTa = "Laptop Dell XPS 13, RAM 16GB, SSD 512GB",
                    ViTri = "Phong CNTT, Tang 2",
                    SucChua = null,
                    AnhMinhHoa = "/images/laptop-dell.jpg",
                    KhaDung = true,
                    LoaiTaiNguyenId = 5, // Laptop
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new TaiNguyen
                {
                    TenTaiNguyen = "Phong A1.202",
                    MoTa = "Phong hoc nho, phu hop cho nhom nho",
                    ViTri = "Toa nha A1, Tang 2",
                    SucChua = 25,
                    AnhMinhHoa = "/images/phong-a1-202.jpg",
                    KhaDung = true,
                    LoaiTaiNguyenId = 1, // Phong hoc
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new TaiNguyen
                {
                    TenTaiNguyen = "May chieu 104",
                    MoTa = "May chieu BenQ, phu hop cho phong nho",
                    ViTri = "Kho thiet bi, Tang 1",
                    SucChua = null,
                    AnhMinhHoa = "/images/may-chieu-104.jpg",
                    KhaDung = false,
                    DangBaoTri = true,
                    GhiChuBaoTri = "Dang bao tri, du kien hoan thanh trong 2 ngay",
                    LoaiTaiNguyenId = 4, // May chieu
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                }
            };

            context.TaiNguyens.AddRange(taiNguyens);
            context.SaveChanges();

            // Tao lich dat cho mau - su dung static values
            var lichDatCho = new List<LichTaiNguyen>
            {
                new LichTaiNguyen
                {
                    NguoiDungId = 2, // Sinh vien
                    TaiNguyenId = 1, // Phong A1.201
                    ThoiGianBatDau = new DateTime(2024, 1, 2, 8, 0, 0, DateTimeKind.Utc), // Static date
                    ThoiGianKetThuc = new DateTime(2024, 1, 2, 10, 0, 0, DateTimeKind.Utc), // Static date
                    MucDichSuDung = "Hoc nhom mon Lap trinh Web",
                    GhiChu = "Can may chieu de thuyet trinh",
                    TrangThaiDatCho = "Approved",
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), // Static date
                    NguoiDuyetId = 1, // Admin duyet
                    NgayDuyet = new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc) // Static date
                },
                new LichTaiNguyen
                {
                    NguoiDungId = 2, // Sinh vien
                    TaiNguyenId = 2, // Phong Lab CNTT
                    ThoiGianBatDau = new DateTime(2024, 1, 3, 14, 0, 0, DateTimeKind.Utc), // Static date
                    ThoiGianKetThuc = new DateTime(2024, 1, 3, 16, 0, 0, DateTimeKind.Utc), // Static date
                    MucDichSuDung = "Thuc hanh lap trinh C++",
                    GhiChu = "Can may tinh de thuc hanh",
                    TrangThaiDatCho = "Pending",
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) // Static date
                },
                new LichTaiNguyen
                {
                    NguoiDungId = 2, // Sinh vien
                    TaiNguyenId = 4, // May chieu 103
                    ThoiGianBatDau = new DateTime(2024, 1, 4, 9, 0, 0, DateTimeKind.Utc), // Static date
                    ThoiGianKetThuc = new DateTime(2024, 1, 4, 11, 0, 0, DateTimeKind.Utc), // Static date
                    MucDichSuDung = "Thuyet trinh du an tot nghiep",
                    GhiChu = "Can may chieu de thuyet trinh",
                    TrangThaiDatCho = "Approved",
                    NgayTao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), // Static date
                    NguoiDuyetId = 1, // Admin duyet
                    NgayDuyet = new DateTime(2024, 1, 1, 11, 0, 0, DateTimeKind.Utc) // Static date
                }
            };

            context.LichTaiNguyens.AddRange(lichDatCho);
            context.SaveChanges();
        }
    }
} 