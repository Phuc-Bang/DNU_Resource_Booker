using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using Moq;
using Xunit;
using DNUResourceBooker.API.Services;
using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DNUResourceBooker.API.Tests.Services
{
    public class NguoiDungServiceTests : TestBase
    {
        private readonly INguoiDungService _nguoiDungService;

        public NguoiDungServiceTests()
        {
            _nguoiDungService = ServiceProvider.GetRequiredService<INguoiDungService>();
        }

        [Fact]
        public async Task DangKyAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var registerDto = new RegisterDTO
            {
                Email = "newuser@dnu.edu.vn",
                MatKhau = "Test123!",
                XacNhanMatKhau = "Test123!",
                HoTen = "New User",
                SoDienThoai = "0123456789",
                MaSinhVien = "SV2024001"
            };

            // Act
            var result = await _nguoiDungService.DangKyAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.ThongBao.Should().Contain("Dang ky thanh cong");
            
            // Verify user was created in database
            var createdUser = await Context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
            createdUser.Should().NotBeNull();
            createdUser!.HoTen.Should().Be(registerDto.HoTen);
            createdUser.DaXacThucEmail.Should().BeFalse();
            createdUser.MaXacThucEmail.Should().NotBeNullOrEmpty();

            // Verify email was sent
            MockEmailService.Verify(x => x.GuiEmailXacThucAsync(
                registerDto.Email, 
                It.IsAny<string>(), 
                registerDto.HoTen), Times.Once);
        }

        [Fact]
        public async Task DangKyAsync_WithExistingEmail_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var existingUser = await CreateTestUserAsync("existing@dnu.edu.vn");
            
            var registerDto = new RegisterDTO
            {
                Email = existingUser.Email,
                MatKhau = "Test123!",
                XacNhanMatKhau = "Test123!",
                HoTen = "New User"
            };

            // Act
            var result = await _nguoiDungService.DangKyAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Email da duoc su dung");
        }

        [Fact]
        public async Task DangKyAsync_WithInvalidPassword_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var registerDto = new RegisterDTO
            {
                Email = "newuser@dnu.edu.vn",
                MatKhau = "123", // Too short
                XacNhanMatKhau = "123",
                HoTen = "New User"
            };

            // Act
            var result = await _nguoiDungService.DangKyAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
        }

        [Fact]
        public async Task DangNhapAsync_WithValidCredentials_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");
            
            var loginDto = new LoginDTO
            {
                Email = user.Email,
                MatKhau = "Test123!"
            };

            // Act
            var result = await _nguoiDungService.DangNhapAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNullOrEmpty();
            result.ThongBao.Should().Contain("Dang nhap thanh cong");

            // Verify JWT token was generated
            MockJwtService.Verify(x => x.TaoJwtToken(It.IsAny<Models.NguoiDung>()), Times.Once);
        }

        [Fact]
        public async Task DangNhapAsync_WithInvalidEmail_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var loginDto = new LoginDTO
            {
                Email = "nonexistent@dnu.edu.vn",
                MatKhau = "Test123!"
            };

            // Act
            var result = await _nguoiDungService.DangNhapAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Email hoac mat khau khong dung");
        }

        [Fact]
        public async Task DangNhapAsync_WithInvalidPassword_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");
            
            var loginDto = new LoginDTO
            {
                Email = user.Email,
                MatKhau = "WrongPassword"
            };

            // Act
            var result = await _nguoiDungService.DangNhapAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Email hoac mat khau khong dung");
        }

        [Fact]
        public async Task DangNhapAsync_WithLockedAccount_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("locked@dnu.edu.vn");
            user.TrangThaiHoatDong = false;
            await Context.SaveChangesAsync();
            
            var loginDto = new LoginDTO
            {
                Email = user.Email,
                MatKhau = "Test123!"
            };

            // Act
            var result = await _nguoiDungService.DangNhapAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Tai khoan da bi khoa");
        }

        [Fact]
        public async Task LayThongTinNguoiDungAsync_WithValidId_ShouldReturnUserInfo()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");

            // Act
            var result = await _nguoiDungService.LayThongTinNguoiDungAsync(user.NguoiDungId);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.Email.Should().Be(user.Email);
            result.DuLieu.HoTen.Should().Be(user.HoTen);
        }

        [Fact]
        public async Task LayThongTinNguoiDungAsync_WithInvalidId_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();

            // Act
            var result = await _nguoiDungService.LayThongTinNguoiDungAsync(999);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Khong tim thay nguoi dung");
        }

        [Fact]
        public async Task XacThucEmailAsync_WithValidCode_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("unverified@dnu.edu.vn");
            user.DaXacThucEmail = false;
            user.MaXacThucEmail = "123456";
            await Context.SaveChangesAsync();

            // Act
            var result = await _nguoiDungService.XacThucEmailAsync(user.Email, user.MaXacThucEmail);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.ThongBao.Should().Contain("Xac thuc email thanh cong");

            // Verify user is now verified
            var updatedUser = await Context.NguoiDungs.FindAsync(user.NguoiDungId);
            updatedUser!.DaXacThucEmail.Should().BeTrue();
        }

        [Fact]
        public async Task XacThucEmailAsync_WithInvalidCode_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("unverified@dnu.edu.vn");
            user.DaXacThucEmail = false;
            user.MaXacThucEmail = "123456";
            await Context.SaveChangesAsync();

            // Act
            var result = await _nguoiDungService.XacThucEmailAsync(user.Email, "wrong-code");

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Ma xac thuc khong dung");
        }

        [Fact]
        public async Task DoiMatKhauAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");
            var doiMatKhauDto = new DoiMatKhauDTO
            {
                MatKhauCu = "Test123!",
                MatKhauMoi = "NewPassword123!",
                XacNhanMatKhauMoi = "NewPassword123!"
            };

            // Act
            var result = await _nguoiDungService.DoiMatKhauAsync(user.NguoiDungId, doiMatKhauDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.ThongBao.Should().Contain("Doi mat khau thanh cong");

            // Verify password was changed
            var updatedUser = await Context.NguoiDungs.FindAsync(user.NguoiDungId);
            BCrypt.Net.BCrypt.Verify(doiMatKhauDto.MatKhauMoi, updatedUser!.MatKhauHash).Should().BeTrue();
        }

        [Fact]
        public async Task DoiMatKhauAsync_WithWrongOldPassword_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");
            var doiMatKhauDto = new DoiMatKhauDTO
            {
                MatKhauCu = "WrongPassword",
                MatKhauMoi = "NewPassword123!",
                XacNhanMatKhauMoi = "NewPassword123!"
            };

            // Act
            var result = await _nguoiDungService.DoiMatKhauAsync(user.NguoiDungId, doiMatKhauDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Mat khau cu khong dung");
        }
    }
} 