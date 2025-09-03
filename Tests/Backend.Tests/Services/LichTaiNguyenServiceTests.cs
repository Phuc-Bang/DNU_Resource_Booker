using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using FluentAssertions;
using Moq;
using Xunit;
using DNUResourceBooker.API.Services;
using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DNUResourceBooker.API.Tests.Services
{
    public class LichTaiNguyenServiceTests : TestBase
    {
        private readonly ILichTaiNguyenService _lichTaiNguyenService;

        public LichTaiNguyenServiceTests()
        {
            _lichTaiNguyenService = ServiceProvider.GetRequiredService<ILichTaiNguyenService>();
        }

        [Fact]
        public async Task DatChoAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var createDto = new LichTaiNguyenCreateDTO
            {
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9), // Tomorrow 9 AM
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11), // Tomorrow 11 AM
                MucDichSuDung = "Test booking",
                GhiChu = "Test note"
            };

            // Act
            var result = await _lichTaiNguyenService.DatChoAsync(user.NguoiDungId, createDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.TaiNguyenId.Should().Be(resource.TaiNguyenId);
            result.DuLieu.NguoiDungId.Should().Be(user.NguoiDungId);
            result.DuLieu.TrangThaiDatCho.Should().Be("Pending");

            // Verify booking was created in database
            var createdBooking = await Context.LichTaiNguyens.FirstOrDefaultAsync(b => 
                b.TaiNguyenId == resource.TaiNguyenId && b.NguoiDungId == user.NguoiDungId);
            createdBooking.Should().NotBeNull();
            createdBooking!.TrangThaiDatCho.Should().Be("Pending");
        }

        [Fact]
        public async Task DatChoAsync_WithTimeConflict_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user1 = await CreateTestUserAsync("user1@dnu.edu.vn");
            var user2 = await CreateTestUserAsync("user2@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            // Create first booking
            var existingBooking = new Models.LichTaiNguyen
            {
                NguoiDungId = user1.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Existing booking",
                TrangThaiDatCho = "Approved",
                NgayTao = DateTime.Now
            };
            Context.LichTaiNguyens.Add(existingBooking);
            await Context.SaveChangesAsync();

            // Try to create conflicting booking
            var createDto = new LichTaiNguyenCreateDTO
            {
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(10), // Overlaps with existing
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(12),
                MucDichSuDung = "Conflicting booking"
            };

            // Act
            var result = await _lichTaiNguyenService.DatChoAsync(user2.NguoiDungId, createDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Khung gio nay da co nguoi dat truoc");
        }

        [Fact]
        public async Task LayDanhSachLichDatAsync_ShouldReturnAllBookings()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking1 = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Booking 1",
                TrangThaiDatCho = "Approved",
                NgayTao = DateTime.Now
            };
            
            var booking2 = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(2).AddHours(14),
                ThoiGianKetThuc = DateTime.Now.AddDays(2).AddHours(16),
                MucDichSuDung = "Booking 2",
                TrangThaiDatCho = "Pending",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.AddRange(booking1, booking2);
            await Context.SaveChangesAsync();

            var searchDto = new LichTaiNguyenSearchDTO();

            // Act
            var result = await _lichTaiNguyenService.LayDanhSachLichDatAsync(searchDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.Count.Should().BeGreaterThanOrEqualTo(2);
        }

        [Fact]
        public async Task LayDanhSachLichDatAsync_WithUserFilter_ShouldFilterResults()
        {
            // Arrange
            await SeedTestDataAsync();
            var user1 = await CreateTestUserAsync("user1@dnu.edu.vn");
            var user2 = await CreateTestUserAsync("user2@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking1 = new Models.LichTaiNguyen
            {
                NguoiDungId = user1.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "User 1 booking",
                TrangThaiDatCho = "Approved",
                NgayTao = DateTime.Now
            };
            
            var booking2 = new Models.LichTaiNguyen
            {
                NguoiDungId = user2.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(2).AddHours(14),
                ThoiGianKetThuc = DateTime.Now.AddDays(2).AddHours(16),
                MucDichSuDung = "User 2 booking",
                TrangThaiDatCho = "Pending",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.AddRange(booking1, booking2);
            await Context.SaveChangesAsync();

            var searchDto = new LichTaiNguyenSearchDTO
            {
                NguoiDungId = user1.NguoiDungId
            };

            // Act
            var result = await _lichTaiNguyenService.LayDanhSachLichDatAsync(searchDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.All(b => b.NguoiDungId == user1.NguoiDungId).Should().BeTrue();
        }

        [Fact]
        public async Task LayLichDatTheoIdAsync_WithValidId_ShouldReturnBooking()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Test booking",
                TrangThaiDatCho = "Approved",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(booking);
            await Context.SaveChangesAsync();

            // Act
            var result = await _lichTaiNguyenService.LayLichDatTheoIdAsync(booking.LichTaiNguyenId);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.LichTaiNguyenId.Should().Be(booking.LichTaiNguyenId);
            result.DuLieu.MucDichSuDung.Should().Be(booking.MucDichSuDung);
        }

        [Fact]
        public async Task LayLichDatTheoIdAsync_WithInvalidId_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();

            // Act
            var result = await _lichTaiNguyenService.LayLichDatTheoIdAsync(999);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Khong tim thay lich dat");
        }

        [Fact]
        public async Task HuyLichDatAsync_WithValidBooking_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Test booking",
                TrangThaiDatCho = "Pending",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(booking);
            await Context.SaveChangesAsync();

            // Act
            var result = await _lichTaiNguyenService.HuyLichDatAsync(booking.LichTaiNguyenId, user.NguoiDungId);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.ThongBao.Should().Contain("Huy thanh cong");

            // Verify booking was cancelled
            var cancelledBooking = await Context.LichTaiNguyens.FindAsync(booking.LichTaiNguyenId);
            cancelledBooking!.TrangThaiDatCho.Should().Be("CancelledByUser");
        }

        [Fact]
        public async Task HuyLichDatAsync_WithAlreadyCancelledBooking_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Test booking",
                TrangThaiDatCho = "CancelledByUser",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(booking);
            await Context.SaveChangesAsync();

            // Act
            var result = await _lichTaiNguyenService.HuyLichDatAsync(booking.LichTaiNguyenId, user.NguoiDungId);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Lich dat da bi huy");
        }

        [Fact]
        public async Task DuyetLichDatAsync_WithValidBooking_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var admin = await CreateTestUserAsync("admin@dnu.edu.vn", "Admin");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Test booking",
                TrangThaiDatCho = "Pending",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(booking);
            await Context.SaveChangesAsync();

            var duyetDto = new LichTaiNguyenDuyetDTO
            {
                TrangThaiDatCho = "Approved",
                GhiChu = "Approved by admin"
            };

            // Act
            var result = await _lichTaiNguyenService.DuyetLichDatAsync(booking.LichTaiNguyenId, admin.NguoiDungId, duyetDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.ThongBao.Should().Contain("Duyet thanh cong");

            // Verify booking was approved
            var approvedBooking = await Context.LichTaiNguyens.FindAsync(booking.LichTaiNguyenId);
            approvedBooking!.TrangThaiDatCho.Should().Be("Approved");
            approvedBooking.NguoiDuyetId.Should().Be(admin.NguoiDungId);
            approvedBooking.NgayDuyet.Should().NotBeNull();
        }

        [Fact]
        public async Task DuyetLichDatAsync_WithNonPendingBooking_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var admin = await CreateTestUserAsync("admin@dnu.edu.vn", "Admin");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Test booking",
                TrangThaiDatCho = "Approved", // Already approved
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(booking);
            await Context.SaveChangesAsync();

            var duyetDto = new LichTaiNguyenDuyetDTO
            {
                TrangThaiDatCho = "Approved"
            };

            // Act
            var result = await _lichTaiNguyenService.DuyetLichDatAsync(booking.LichTaiNguyenId, admin.NguoiDungId, duyetDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Chi duoc duyet lich dat dang cho duyet");
        }

        [Fact]
        public async Task LayLichKhaDungAsync_ShouldReturnAvailableSlots()
        {
            // Arrange
            await SeedTestDataAsync();
            var resource = await CreateTestResourceAsync("Test Resource");
            
            // Create a booking for tomorrow 9-11 AM
            var existingBooking = new Models.LichTaiNguyen
            {
                NguoiDungId = 1,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Existing booking",
                TrangThaiDatCho = "Approved",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(existingBooking);
            await Context.SaveChangesAsync();

            var khaDungDto = new LichTaiNguyenKhaDungDTO
            {
                TaiNguyenId = resource.TaiNguyenId,
                Ngay = DateTime.Now.AddDays(1).Date
            };

            // Act
            var result = await _lichTaiNguyenService.LayLichKhaDungAsync(khaDungDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            // Should return available slots (not 9-11 AM)
        }

        [Fact]
        public async Task CapNhatLichDatAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("user@dnu.edu.vn");
            var resource = await CreateTestResourceAsync("Test Resource");
            
            var booking = new Models.LichTaiNguyen
            {
                NguoiDungId = user.NguoiDungId,
                TaiNguyenId = resource.TaiNguyenId,
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(9),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(11),
                MucDichSuDung = "Original purpose",
                TrangThaiDatCho = "Pending",
                NgayTao = DateTime.Now
            };

            Context.LichTaiNguyens.Add(booking);
            await Context.SaveChangesAsync();

            var updateDto = new LichTaiNguyenUpdateDTO
            {
                ThoiGianBatDau = DateTime.Now.AddDays(1).AddHours(10),
                ThoiGianKetThuc = DateTime.Now.AddDays(1).AddHours(12),
                MucDichSuDung = "Updated purpose",
                GhiChu = "Updated note"
            };

            // Act
            var result = await _lichTaiNguyenService.CapNhatLichDatAsync(booking.LichTaiNguyenId, updateDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.MucDichSuDung.Should().Be(updateDto.MucDichSuDung);

            // Verify booking was updated
            var updatedBooking = await Context.LichTaiNguyens.FindAsync(booking.LichTaiNguyenId);
            updatedBooking!.MucDichSuDung.Should().Be(updateDto.MucDichSuDung);
            updatedBooking.NgayCapNhat.Should().NotBeNull();
        }
    }
} 