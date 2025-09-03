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
    public class TaiNguyenServiceTests : TestBase
    {
        private readonly ITaiNguyenService _taiNguyenService;

        public TaiNguyenServiceTests()
        {
            _taiNguyenService = ServiceProvider.GetRequiredService<ITaiNguyenService>();
        }

        [Fact]
        public async Task LayDanhSachTaiNguyenAsync_ShouldReturnAllResources()
        {
            // Arrange
            await SeedTestDataAsync();
            var resource1 = await CreateTestResourceAsync("Phong A1.201");
            var resource2 = await CreateTestResourceAsync("Phong A1.202");

            var searchDto = new TaiNguyenSearchDTO();

            // Act
            var result = await _taiNguyenService.LayDanhSachTaiNguyenAsync(searchDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.Count.Should().BeGreaterThanOrEqualTo(2);
            result.DuLieu.Should().Contain(r => r.TenTaiNguyen == "Phong A1.201");
            result.DuLieu.Should().Contain(r => r.TenTaiNguyen == "Phong A1.202");
        }

        [Fact]
        public async Task LayDanhSachTaiNguyenAsync_WithSearchTerm_ShouldFilterResults()
        {
            // Arrange
            await SeedTestDataAsync();
            await CreateTestResourceAsync("Phong A1.201");
            await CreateTestResourceAsync("Phong B2.101");

            var searchDto = new TaiNguyenSearchDTO
            {
                TenTaiNguyen = "A1"
            };

            // Act
            var result = await _taiNguyenService.LayDanhSachTaiNguyenAsync(searchDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.All(r => r.TenTaiNguyen.Contains("A1")).Should().BeTrue();
        }

        [Fact]
        public async Task LayTaiNguyenTheoIdAsync_WithValidId_ShouldReturnResource()
        {
            // Arrange
            await SeedTestDataAsync();
            var resource = await CreateTestResourceAsync("Test Resource");

            // Act
            var result = await _taiNguyenService.LayTaiNguyenTheoIdAsync(resource.TaiNguyenId);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.TaiNguyenId.Should().Be(resource.TaiNguyenId);
            result.DuLieu.TenTaiNguyen.Should().Be(resource.TenTaiNguyen);
        }

        [Fact]
        public async Task LayTaiNguyenTheoIdAsync_WithInvalidId_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();

            // Act
            var result = await _taiNguyenService.LayTaiNguyenTheoIdAsync(999);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Khong tim thay tai nguyen");
        }

        [Fact]
        public async Task ThemTaiNguyenAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var loaiTaiNguyen = await Context.LoaiTaiNguyens.FirstAsync();
            
            var createDto = new TaiNguyenCreateDTO
            {
                TenTaiNguyen = "New Resource",
                MoTa = "New resource description",
                ViTri = "New location",
                SucChua = 30,
                LoaiTaiNguyenId = loaiTaiNguyen.LoaiTaiNguyenId
            };

            // Act
            var result = await _taiNguyenService.ThemTaiNguyenAsync(createDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.TenTaiNguyen.Should().Be(createDto.TenTaiNguyen);
            result.DuLieu.MoTa.Should().Be(createDto.MoTa);

            // Verify resource was created in database
            var createdResource = await Context.TaiNguyens.FirstOrDefaultAsync(r => r.TenTaiNguyen == createDto.TenTaiNguyen);
            createdResource.Should().NotBeNull();
            createdResource!.KhaDung.Should().BeTrue();
        }

        [Fact]
        public async Task ThemTaiNguyenAsync_WithInvalidLoaiTaiNguyenId_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            
            var createDto = new TaiNguyenCreateDTO
            {
                TenTaiNguyen = "New Resource",
                MoTa = "New resource description",
                LoaiTaiNguyenId = 999 // Invalid ID
            };

            // Act
            var result = await _taiNguyenService.ThemTaiNguyenAsync(createDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Loai tai nguyen khong ton tai");
        }

        [Fact]
        public async Task CapNhatTaiNguyenAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var resource = await CreateTestResourceAsync("Original Name");
            var loaiTaiNguyen = await Context.LoaiTaiNguyens.FirstAsync();
            
            var updateDto = new TaiNguyenUpdateDTO
            {
                TenTaiNguyen = "Updated Name",
                MoTa = "Updated description",
                ViTri = "Updated location",
                SucChua = 40,
                LoaiTaiNguyenId = loaiTaiNguyen.LoaiTaiNguyenId
            };

            // Act
            var result = await _taiNguyenService.CapNhatTaiNguyenAsync(resource.TaiNguyenId, updateDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.TenTaiNguyen.Should().Be(updateDto.TenTaiNguyen);
            result.DuLieu.MoTa.Should().Be(updateDto.MoTa);

            // Verify resource was updated in database
            var updatedResource = await Context.TaiNguyens.FindAsync(resource.TaiNguyenId);
            updatedResource!.TenTaiNguyen.Should().Be(updateDto.TenTaiNguyen);
            updatedResource.NgayCapNhat.Should().NotBeNull();
        }

        [Fact]
        public async Task CapNhatTaiNguyenAsync_WithInvalidId_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();
            var loaiTaiNguyen = await Context.LoaiTaiNguyens.FirstAsync();
            
            var updateDto = new TaiNguyenUpdateDTO
            {
                TenTaiNguyen = "Updated Name",
                LoaiTaiNguyenId = loaiTaiNguyen.LoaiTaiNguyenId
            };

            // Act
            var result = await _taiNguyenService.CapNhatTaiNguyenAsync(999, updateDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Khong tim thay tai nguyen");
        }

        [Fact]
        public async Task XoaTaiNguyenAsync_WithValidId_ShouldSucceed()
        {
            // Arrange
            await SeedTestDataAsync();
            var resource = await CreateTestResourceAsync("Resource to Delete");

            // Act
            var result = await _taiNguyenService.XoaTaiNguyenAsync(resource.TaiNguyenId);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.ThongBao.Should().Contain("Xoa thanh cong");

            // Verify resource was deleted from database
            var deletedResource = await Context.TaiNguyens.FindAsync(resource.TaiNguyenId);
            deletedResource.Should().BeNull();
        }

        [Fact]
        public async Task XoaTaiNguyenAsync_WithInvalidId_ShouldFail()
        {
            // Arrange
            await SeedTestDataAsync();

            // Act
            var result = await _taiNguyenService.XoaTaiNguyenAsync(999);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeFalse();
            result.ThongBao.Should().Contain("Khong tim thay tai nguyen");
        }

        [Fact]
        public async Task LayDanhSachLoaiTaiNguyenAsync_ShouldReturnAllTypes()
        {
            // Arrange
            await SeedTestDataAsync();

            // Act
            var result = await _taiNguyenService.LayDanhSachLoaiTaiNguyenAsync();

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.Count.Should().BeGreaterThanOrEqualTo(2);
            result.DuLieu.Should().Contain(t => t.TenLoai == "Phong hoc");
            result.DuLieu.Should().Contain(t => t.TenLoai == "Phong lab");
        }

        [Fact]
        public async Task LayDanhSachTaiNguyenAsync_WithAvailabilityFilter_ShouldFilterResults()
        {
            // Arrange
            await SeedTestDataAsync();
            var availableResource = await CreateTestResourceAsync("Available Resource");
            var unavailableResource = await CreateTestResourceAsync("Unavailable Resource");
            unavailableResource.KhaDung = false;
            await Context.SaveChangesAsync();

            var searchDto = new TaiNguyenSearchDTO
            {
                KhaDung = true
            };

            // Act
            var result = await _taiNguyenService.LayDanhSachTaiNguyenAsync(searchDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.All(r => r.KhaDung).Should().BeTrue();
            result.DuLieu.Should().Contain(r => r.TenTaiNguyen == "Available Resource");
            result.DuLieu.Should().NotContain(r => r.TenTaiNguyen == "Unavailable Resource");
        }

        [Fact]
        public async Task LayDanhSachTaiNguyenAsync_WithMaintenanceFilter_ShouldFilterResults()
        {
            // Arrange
            await SeedTestDataAsync();
            var normalResource = await CreateTestResourceAsync("Normal Resource");
            var maintenanceResource = await CreateTestResourceAsync("Maintenance Resource");
            maintenanceResource.DangBaoTri = true;
            maintenanceResource.GhiChuBaoTri = "Under maintenance";
            await Context.SaveChangesAsync();

            var searchDto = new TaiNguyenSearchDTO
            {
                DangBaoTri = true
            };

            // Act
            var result = await _taiNguyenService.LayDanhSachTaiNguyenAsync(searchDto);

            // Assert
            result.Should().NotBeNull();
            result.ThanhCong.Should().BeTrue();
            result.DuLieu.Should().NotBeNull();
            result.DuLieu!.All(r => r.DangBaoTri).Should().BeTrue();
            result.DuLieu.Should().Contain(r => r.TenTaiNguyen == "Maintenance Resource");
            result.DuLieu.Should().NotContain(r => r.TenTaiNguyen == "Normal Resource");
        }
    }
} 