using DNUResourceBooker.API.Controllers;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using DNUResourceBooker.API.Controllers;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DNUResourceBooker.API.Tests.Controllers
{
    public class AuthControllerTests : TestBase
    {
        private readonly AuthController _authController;

        public AuthControllerTests()
        {
            var nguoiDungService = ServiceProvider.GetRequiredService<INguoiDungService>();
            _authController = new AuthController(nguoiDungService);
        }

        [Fact]
        public async Task DangKy_WithValidData_ShouldReturnOk()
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
            var result = await _authController.DangKy(registerDto);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task DangKy_WithExistingEmail_ShouldReturnBadRequest()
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
            var result = await _authController.DangKy(registerDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task DangNhap_WithValidCredentials_ShouldReturnOk()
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
            var result = await _authController.DangNhap(loginDto);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task DangNhap_WithInvalidCredentials_ShouldReturnBadRequest()
        {
            // Arrange
            await SeedTestDataAsync();
            var loginDto = new LoginDTO
            {
                Email = "nonexistent@dnu.edu.vn",
                MatKhau = "WrongPassword"
            };

            // Act
            var result = await _authController.DangNhap(loginDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task XacThucEmail_WithValidCode_ShouldReturnOk()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("unverified@dnu.edu.vn");
            user.DaXacThucEmail = false;
            user.MaXacThucEmail = "123456";
            await Context.SaveChangesAsync();

            // Act
            var result = await _authController.XacThucEmail(user.Email, user.MaXacThucEmail);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task XacThucEmail_WithInvalidCode_ShouldReturnBadRequest()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("unverified@dnu.edu.vn");
            user.DaXacThucEmail = false;
            user.MaXacThucEmail = "123456";
            await Context.SaveChangesAsync();

            // Act
            var result = await _authController.XacThucEmail(user.Email, "wrong-code");

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task GuiLaiXacThuc_WithValidEmail_ShouldReturnOk()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("unverified@dnu.edu.vn");
            user.DaXacThucEmail = false;
            await Context.SaveChangesAsync();

            // Act
            var result = await _authController.GuiLaiXacThuc(user.Email);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task QuenMatKhau_WithValidEmail_ShouldReturnOk()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");

            // Act
            var result = await _authController.QuenMatKhau(user.Email);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task DatLaiMatKhau_WithValidData_ShouldReturnOk()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");
            user.MaXacThucEmail = "123456";
            await Context.SaveChangesAsync();

            // Act
            var result = await _authController.DatLaiMatKhau(user.Email, "123456", "NewPassword123!");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task DatLaiMatKhau_WithInvalidCode_ShouldReturnBadRequest()
        {
            // Arrange
            await SeedTestDataAsync();
            var user = await CreateTestUserAsync("test@dnu.edu.vn");
            user.MaXacThucEmail = "123456";
            await Context.SaveChangesAsync();

            // Act
            var result = await _authController.DatLaiMatKhau(user.Email, "wrong-code", "NewPassword123!");

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().NotBeNull();
        }
    }
} 