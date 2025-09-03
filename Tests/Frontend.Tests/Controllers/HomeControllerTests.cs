using DNUResourceBooker.Web.Controllers;
using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FluentAssertions;
using System.Threading.Tasks;

namespace DNUResourceBooker.Web.Tests.Controllers
{
    public class HomeControllerTests
    {
        [Fact]
        public async Task Index_ShouldReturnView_WhenUserIsAuthenticated()
        {
            // Arrange
            var mockAuthService = new Mock<IAuthService>();
            mockAuthService.Setup(service => service.KiemTraDangNhap()).Returns(true);
            var mockTaiNguyenService = new Mock<ITaiNguyenService>();
            var mockDatChoService = new Mock<IDatChoService>();
            var controller = new HomeController(mockAuthService.Object, mockTaiNguyenService.Object, mockDatChoService.Object);

            // Act
            var result = await controller.Index();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Index_ShouldRedirectToLogin_WhenUserIsNotAuthenticated()
        {
            // Arrange
            var mockAuthService = new Mock<IAuthService>();
            mockAuthService.Setup(service => service.KiemTraDangNhap()).Returns(false);
            var mockTaiNguyenService = new Mock<ITaiNguyenService>();
            var mockDatChoService = new Mock<IDatChoService>();
            var controller = new HomeController(mockAuthService.Object, mockTaiNguyenService.Object, mockDatChoService.Object);

            // Act
            var result = await controller.Index();

            // Assert
            result.Should().BeOfType<RedirectToActionResult>().Which.ActionName.Should().Be("Login");
            result.Should().BeOfType<RedirectToActionResult>().Which.ControllerName.Should().Be("Auth");
        }
    }
} 