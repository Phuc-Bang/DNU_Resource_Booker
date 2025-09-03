using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using DNUResourceBooker.API.Controllers;
using DNUResourceBooker.API.Services;
using DNUResourceBooker.API.DTOs;
using DNUResourceBooker.API.Models;

namespace Backend.Tests.Controllers
{
    public class TaiNguyenControllerTests
    {
        private readonly Mock<ITaiNguyenService> _mockService;
        private readonly TaiNguyenController _controller;

        public TaiNguyenControllerTests()
        {
            _mockService = new Mock<ITaiNguyenService>();
            _controller = new TaiNguyenController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsListOfTaiNguyen()
        {
            // Arrange
            var resourceList = new List<TaiNguyenDTO> { new TaiNguyenDTO { Id = 1 }, new TaiNguyenDTO { Id = 2 } };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(resourceList);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<TaiNguyenDTO>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task Create_ValidInput_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new TaiNguyenCreateDTO { Ten = "Phòng họp" };
            var createdDto = new TaiNguyenDTO { Id = 10, Ten = "Phòng họp" };
            _mockService.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdDto);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnValue = Assert.IsType<TaiNguyenDTO>(createdResult.Value);
            Assert.Equal(10, returnValue.Id);
        }

        [Fact]
        public async Task Create_InvalidInput_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Ten", "Required");
            var createDto = new TaiNguyenCreateDTO();

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetAll_ThrowsException_Returns500()
        {
            // Arrange
            _mockService.Setup(s => s.GetAllAsync()).ThrowsAsync(new System.Exception("DB error"));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }

        [Fact]
        public async Task Create_UserWithoutAdminRole_ReturnsForbidden()
        {
            // Arrange
            // Giả lập user không có quyền admin (nếu controller có kiểm tra role)
            // Ở đây chỉ minh họa, thực tế cần mock HttpContext/User
            _controller.ControllerContext = new ControllerContext();
            // ... setup context nếu cần
            var createDto = new TaiNguyenCreateDTO { Ten = "Phòng họp" };
            _mockService.Setup(s => s.CreateAsync(createDto)).ThrowsAsync(new System.UnauthorizedAccessException());

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, objectResult.StatusCode);
        }
    }
} 