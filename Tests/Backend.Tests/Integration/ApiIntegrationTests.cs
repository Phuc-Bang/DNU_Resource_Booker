using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace DNUResourceBooker.API.Tests.Integration
{
    public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public ApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace the database with in-memory database
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<DNUContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddDbContext<DNUContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid().ToString());
                    });

                    // Create a new service provider
                    var serviceProvider = services.BuildServiceProvider();

                    // Create a scope to obtain a reference to the database context
                    using (var scope = serviceProvider.CreateScope())
                    {
                        var scopedServices = scope.ServiceProvider;
                        var db = scopedServices.GetRequiredService<DNUContext>();

                        // Ensure the database is created
                        db.Database.EnsureCreated();

                        try
                        {
                            // Seed the database with test data
                            SeedTestData(db);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"An error occurred seeding the database: {ex.Message}");
                        }
                    }
                });
            });

            _client = _factory.CreateClient();
        }

        private void SeedTestData(DNUContext context)
        {
            // Add roles
            if (!context.VaiTros.Any())
            {
                context.VaiTros.AddRange(
                    new VaiTro { VaiTroId = 1, TenVaiTro = "Admin", MoTa = "Quan tri vien" },
                    new VaiTro { VaiTroId = 2, TenVaiTro = "User", MoTa = "Nguoi dung" }
                );
            }

            // Add resource types
            if (!context.LoaiTaiNguyens.Any())
            {
                context.LoaiTaiNguyens.AddRange(
                    new LoaiTaiNguyen { LoaiTaiNguyenId = 1, TenLoai = "Phong hoc", MoTa = "Phong hoc ly thuyet" },
                    new LoaiTaiNguyen { LoaiTaiNguyenId = 2, TenLoai = "Phong lab", MoTa = "Phong thuc hanh" }
                );
            }

            // Add test user
            if (!context.NguoiDungs.Any())
            {
                context.NguoiDungs.Add(new NguoiDung
                {
                    Email = "test@dnu.edu.vn",
                    MatKhauHash = BCrypt.Net.BCrypt.HashPassword("Test123!"),
                    HoTen = "Test User",
                    VaiTroId = 2,
                    DaXacThucEmail = true,
                    TrangThaiHoatDong = true,
                    NgayTao = DateTime.Now
                });
            }

            // Add test resource
            if (!context.TaiNguyens.Any())
            {
                context.TaiNguyens.Add(new TaiNguyen
                {
                    TenTaiNguyen = "Test Resource",
                    MoTa = "Test resource description",
                    ViTri = "Test location",
                    SucChua = 50,
                    KhaDung = true,
                    LoaiTaiNguyenId = 1,
                    NgayTao = DateTime.Now
                });
            }

            context.SaveChanges();
        }

        [Fact]
        public async Task GetTaiNguyen_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/TaiNguyen");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task GetTaiNguyenById_WithValidId_ShouldReturnOk()
        {
            // Arrange
            var resourceId = 1;

            // Act
            var response = await _client.GetAsync($"/api/TaiNguyen/{resourceId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task GetTaiNguyenById_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var resourceId = 999;

            // Act
            var response = await _client.GetAsync($"/api/TaiNguyen/{resourceId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task PostDangKy_WithValidData_ShouldReturnOk()
        {
            // Arrange
            var registerData = new
            {
                Email = "newuser@dnu.edu.vn",
                MatKhau = "Test123!",
                XacNhanMatKhau = "Test123!",
                HoTen = "New User",
                SoDienThoai = "0123456789",
                MaSinhVien = "SV2024001"
            };

            var json = JsonSerializer.Serialize(registerData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/Auth/dang-ky", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task PostDangKy_WithExistingEmail_ShouldReturnBadRequest()
        {
            // Arrange
            var registerData = new
            {
                Email = "test@dnu.edu.vn", // Existing email
                MatKhau = "Test123!",
                XacNhanMatKhau = "Test123!",
                HoTen = "New User"
            };

            var json = JsonSerializer.Serialize(registerData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/Auth/dang-ky", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task PostDangNhap_WithValidCredentials_ShouldReturnOk()
        {
            // Arrange
            var loginData = new
            {
                Email = "test@dnu.edu.vn",
                MatKhau = "Test123!"
            };

            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/Auth/dang-nhap", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task PostDangNhap_WithInvalidCredentials_ShouldReturnBadRequest()
        {
            // Arrange
            var loginData = new
            {
                Email = "test@dnu.edu.vn",
                MatKhau = "WrongPassword"
            };

            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/Auth/dang-nhap", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetLoaiTaiNguyen_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/TaiNguyen/loai");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task PostQuenMatKhau_WithValidEmail_ShouldReturnOk()
        {
            // Act
            var response = await _client.PostAsync("/api/Auth/quen-mat-khau?email=test@dnu.edu.vn", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task PostQuenMatKhau_WithInvalidEmail_ShouldReturnBadRequest()
        {
            // Act
            var response = await _client.PostAsync("/api/Auth/quen-mat-khau?email=nonexistent@dnu.edu.vn", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetDatCho_WithoutAuthentication_ShouldReturnUnauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/DatCho");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetNguoiDungThongTin_WithoutAuthentication_ShouldReturnUnauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/NguoiDung/thong-tin");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
} 