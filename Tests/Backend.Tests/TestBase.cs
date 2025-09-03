using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using DNUResourceBooker.API.Services;
using DNUResourceBooker.API.Data;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DNUResourceBooker.API.Tests
{
    public abstract class TestBase : IDisposable
    {
        protected DNUContext Context { get; private set; }
        protected IServiceProvider ServiceProvider { get; private set; }
        protected Mock<IEmailService> MockEmailService { get; private set; }
        protected Mock<IJwtService> MockJwtService { get; private set; }

        protected TestBase()
        {
            SetupTestEnvironment();
        }

        private void SetupTestEnvironment()
        {
            // Setup in-memory database
            var services = new ServiceCollection();
            
            services.AddDbContext<DNUContext>(options =>
                options.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));

            // Setup mock services
            MockEmailService = new Mock<IEmailService>();
            MockJwtService = new Mock<IJwtService>();

            services.AddScoped<IEmailService>(_ => MockEmailService.Object);
            services.AddScoped<IJwtService>(_ => MockJwtService.Object);

            // Register real services
            services.AddScoped<INguoiDungService, NguoiDungService>();
            services.AddScoped<ITaiNguyenService, TaiNguyenService>();
            services.AddScoped<ILichTaiNguyenService, LichTaiNguyenService>();

            ServiceProvider = services.BuildServiceProvider();
            Context = ServiceProvider.GetRequiredService<DNUContext>();

            // Ensure database is created
            Context.Database.EnsureCreated();

            // Setup default mock behaviors
            SetupDefaultMocks();
        }

        private void SetupDefaultMocks()
        {
            // Default email service behavior
            MockEmailService.Setup(x => x.GuiEmailXacThucAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(true);
            MockEmailService.Setup(x => x.GuiEmailQuenMatKhauAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(true);

            // Default JWT service behavior
            MockJwtService.Setup(x => x.TaoJwtToken(It.IsAny<Models.NguoiDung>()))
                .Returns("mock-jwt-token");
        }

        protected async Task SeedTestDataAsync()
        {
            // Add test data to in-memory database
            if (!Context.VaiTros.Any())
            {
                Context.VaiTros.AddRange(
                    new Models.VaiTro { VaiTroId = 1, TenVaiTro = "Admin", MoTa = "Quan tri vien" },
                    new Models.VaiTro { VaiTroId = 2, TenVaiTro = "User", MoTa = "Nguoi dung" }
                );
            }

            if (!Context.LoaiTaiNguyens.Any())
            {
                Context.LoaiTaiNguyens.AddRange(
                    new Models.LoaiTaiNguyen { LoaiTaiNguyenId = 1, TenLoai = "Phong hoc", MoTa = "Phong hoc ly thuyet" },
                    new Models.LoaiTaiNguyen { LoaiTaiNguyenId = 2, TenLoai = "Phong lab", MoTa = "Phong thuc hanh" }
                );
            }

            await Context.SaveChangesAsync();
        }

        protected async Task<Models.NguoiDung> CreateTestUserAsync(string email = "test@dnu.edu.vn", string role = "User")
        {
            var vaiTro = await Context.VaiTros.FirstAsync(v => v.TenVaiTro == role);
            
            var user = new Models.NguoiDung
            {
                Email = email,
                MatKhauHash = BCrypt.Net.BCrypt.HashPassword("Test123!"),
                HoTen = "Test User",
                VaiTroId = vaiTro.VaiTroId,
                DaXacThucEmail = true,
                TrangThaiHoatDong = true,
                NgayTao = DateTime.Now
            };

            Context.NguoiDungs.Add(user);
            await Context.SaveChangesAsync();
            return user;
        }

        protected async Task<Models.TaiNguyen> CreateTestResourceAsync(string name = "Test Resource")
        {
            var loaiTaiNguyen = await Context.LoaiTaiNguyens.FirstAsync();
            
            var resource = new Models.TaiNguyen
            {
                TenTaiNguyen = name,
                MoTa = "Test resource description",
                ViTri = "Test location",
                SucChua = 50,
                KhaDung = true,
                LoaiTaiNguyenId = loaiTaiNguyen.LoaiTaiNguyenId,
                NgayTao = DateTime.Now
            };

            Context.TaiNguyens.Add(resource);
            await Context.SaveChangesAsync();
            return resource;
        }

        public void Dispose()
        {
            Context?.Dispose();
            ServiceProvider?.Dispose();
        }
    }
} 