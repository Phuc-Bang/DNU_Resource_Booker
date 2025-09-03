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
    public class NguoiDungControllerTests
    {
        private readonly Mock<INguoiDungService> _mockService;
        private readonly NguoiDungController _controller;

        public NguoiDungControllerTests()
        {
            _mockService = new Mock<INguoiDungService>();
            _controller = new NguoiDungController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsListOfNguoiDung()
        {
            // Arrange
            var userList = new List<NguoiDungDTO> { new NguoiDungDTO { Id = 1 }, new NguoiDungDTO { Id = 2 } };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(userList);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<NguoiDungDTO>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task Create_ValidInput_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new NguoiDungCreateDTO { Email = "test@dnu.edu.vn", Password = "123456" };
            var createdDto = new NguoiDungDTO { Id = 10, Email = "test@dnu.edu.vn" };
            _mockService.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdDto);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnValue = Assert.IsType<NguoiDungDTO>(createdResult.Value);
            Assert.Equal(10, returnValue.Id);
        }

        [Fact]
        public async Task Create_InvalidInput_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Email", "Required");
            var createDto = new NguoiDungCreateDTO();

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
            var createDto = new NguoiDungCreateDTO { Email = "user@dnu.edu.vn", Password = "123456" };
            _mockService.Setup(s => s.CreateAsync(createDto)).ThrowsAsync(new System.UnauthorizedAccessException());

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, objectResult.StatusCode);
        }
    }
} 