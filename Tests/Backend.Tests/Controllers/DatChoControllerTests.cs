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
    public class DatChoControllerTests
    {
        private readonly Mock<ILichTaiNguyenService> _mockLichTaiNguyenService;
        private readonly DatChoController _controller;

        public DatChoControllerTests()
        {
            _mockLichTaiNguyenService = new Mock<ILichTaiNguyenService>();
            _controller = new DatChoController(_mockLichTaiNguyenService.Object);
        }

        [Fact]
        public async Task LayDanhSachLichDat_ReturnsListOfLichTaiNguyen()
        {
            // Arrange
            var searchDTO = new LichTaiNguyenSearchDTO();
            var lichTaiNguyenList = new List<LichTaiNguyenDTO> { new LichTaiNguyenDTO { LichTaiNguyenId = 1 }, new LichTaiNguyenDTO { LichTaiNguyenId = 2 } };
            _mockLichTaiNguyenService.Setup(s => s.LayDanhSachLichDatAsync(searchDTO)).ReturnsAsync(lichTaiNguyenList);

            // Act
            var result = await _controller.LayDanhSachLichDat(searchDTO);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<LichTaiNguyenDTO>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task DatCho_ValidInput_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDTO = new LichTaiNguyenCreateDTO { TaiNguyenId = 1 };
            var result = new ApiResponse<LichTaiNguyenDTO> { ThanhCong = true, DuLieu = new LichTaiNguyenDTO { LichTaiNguyenId = 10, TaiNguyenId = 1 } };
            _mockLichTaiNguyenService.Setup(s => s.DatChoAsync(It.IsAny<int>(), createDTO)).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.DatCho(createDTO);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult);
            var returnValue = Assert.IsType<ApiResponse<LichTaiNguyenDTO>>(createdResult.Value);
            Assert.True(returnValue.ThanhCong);
        }

        [Fact]
        public async Task DatCho_InvalidInput_ReturnsBadRequest()
        {
            // Arrange
            var createDTO = new LichTaiNguyenCreateDTO();
            var result = new ApiResponse<LichTaiNguyenDTO> { ThanhCong = false, ThongBao = "Invalid input" };
            _mockLichTaiNguyenService.Setup(s => s.DatChoAsync(It.IsAny<int>(), createDTO)).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.DatCho(createDTO);

            // Assert
            Assert.IsType<BadRequestObjectResult>(actionResult);
        }

        [Fact]
        public async Task LayDanhSachLichDat_ThrowsException_Returns500()
        {
            // Arrange
            var searchDTO = new LichTaiNguyenSearchDTO();
            _mockLichTaiNguyenService.Setup(s => s.LayDanhSachLichDatAsync(searchDTO)).ThrowsAsync(new System.Exception("DB error"));

            // Act
            var result = await _controller.LayDanhSachLichDat(searchDTO);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }
    }
} 