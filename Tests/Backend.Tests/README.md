# DNU Resource Booker - Backend Tests

Bộ test cases đầy đủ cho backend API của hệ thống DNU Resource Booker.

## 📋 **Tổng quan**

Dự án test bao gồm:

- **Unit Tests**: Test các service layer
- **Controller Tests**: Test các API controllers
- **Integration Tests**: Test toàn bộ API endpoints
- **Test Infrastructure**: Setup database in-memory và mock services

## 🏗️ **Cấu trúc Test**

```
Tests/Backend.Tests/
├── TestBase.cs                    # Base class cho tất cả tests
├── Services/                      # Unit tests cho services
│   ├── NguoiDungServiceTests.cs   # Test user management
│   ├── TaiNguyenServiceTests.cs   # Test resource management
│   └── LichTaiNguyenServiceTests.cs # Test booking management
├── Controllers/                   # Controller tests
│   └── AuthControllerTests.cs     # Test authentication endpoints
├── Integration/                   # Integration tests
│   └── ApiIntegrationTests.cs     # Test full API workflow
└── README.md                      # Hướng dẫn này
```

## 🚀 **Chạy Tests**

### 1. **Chạy tất cả tests**

```bash
cd Tests/Backend.Tests
dotnet test
```

### 2. **Chạy tests với coverage**

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### 3. **Chạy tests cụ thể**

```bash
# Chạy chỉ unit tests
dotnet test --filter "Category=Unit"

# Chạy chỉ integration tests
dotnet test --filter "Category=Integration"

# Chạy test cụ thể
dotnet test --filter "FullyQualifiedName~NguoiDungServiceTests"
```

### 4. **Chạy tests với verbose output**

```bash
dotnet test --verbosity normal
```

## 📊 **Test Categories**

### **1. Unit Tests (Services)**

#### **NguoiDungServiceTests**

- ✅ Đăng ký tài khoản mới
- ✅ Đăng ký với email đã tồn tại
- ✅ Đăng ký với mật khẩu không hợp lệ
- ✅ Đăng nhập với thông tin đúng
- ✅ Đăng nhập với email không tồn tại
- ✅ Đăng nhập với mật khẩu sai
- ✅ Đăng nhập với tài khoản bị khóa
- ✅ Lấy thông tin người dùng
- ✅ Xác thực email
- ✅ Đổi mật khẩu

#### **TaiNguyenServiceTests**

- ✅ Lấy danh sách tài nguyên
- ✅ Tìm kiếm tài nguyên
- ✅ Lấy chi tiết tài nguyên
- ✅ Thêm tài nguyên mới
- ✅ Cập nhật tài nguyên
- ✅ Xóa tài nguyên
- ✅ Lọc theo trạng thái khả dụng
- ✅ Lọc theo trạng thái bảo trì

#### **LichTaiNguyenServiceTests**

- ✅ Đặt chỗ tài nguyên
- ✅ Đặt chỗ với thời gian xung đột
- ✅ Lấy danh sách lịch đặt
- ✅ Lọc lịch đặt theo người dùng
- ✅ Hủy lịch đặt
- ✅ Duyệt lịch đặt (Admin)
- ✅ Lấy lịch khả dụng
- ✅ Cập nhật lịch đặt

### **2. Controller Tests**

#### **AuthControllerTests**

- ✅ POST /api/Auth/dang-ky
- ✅ POST /api/Auth/dang-nhap
- ✅ POST /api/Auth/xac-thuc-email
- ✅ POST /api/Auth/gui-lai-xac-thuc
- ✅ POST /api/Auth/quen-mat-khau
- ✅ POST /api/Auth/dat-lai-mat-khau

### **3. Integration Tests**

#### **ApiIntegrationTests**

- ✅ GET /api/TaiNguyen
- ✅ GET /api/TaiNguyen/{id}
- ✅ GET /api/TaiNguyen/loai
- ✅ POST /api/Auth/dang-ky
- ✅ POST /api/Auth/dang-nhap
- ✅ POST /api/Auth/quen-mat-khau
- ✅ Authentication required endpoints

## 🔧 **Test Infrastructure**

### **TestBase Class**

- Setup in-memory database với Entity Framework
- Mock services (Email, JWT)
- Helper methods để tạo test data
- Automatic cleanup sau mỗi test

### **Test Data**

- Seed data cho VaiTro, LoaiTaiNguyen
- Helper methods tạo test users và resources
- Consistent test data across all tests

### **Mock Services**

- **EmailService**: Mock để không gửi email thật
- **JwtService**: Mock để tạo fake tokens
- **Database**: In-memory database cho isolation

## 📈 **Test Coverage**

### **Coverage Goals**

- **Services**: 90%+ coverage
- **Controllers**: 85%+ coverage
- **Integration**: 70%+ coverage

### **Coverage Report**

```bash
# Generate coverage report
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage

# View coverage (requires ReportGenerator)
reportgenerator -reports:./coverage/coverage.cobertura.xml -targetdir:./coverage/report
```

## 🐛 **Debugging Tests**

### **1. Debug trong Visual Studio**

- Set breakpoints trong test methods
- Right-click test → Debug
- Use Test Explorer để debug

### **2. Debug với VS Code**

```json
// .vscode/launch.json
{
  "name": "Debug Tests",
  "type": "coreclr",
  "request": "launch",
  "program": "dotnet",
  "args": ["test", "--no-build"],
  "cwd": "${workspaceFolder}/Tests/Backend.Tests"
}
```

### **3. Debug với command line**

```bash
dotnet test --logger "console;verbosity=detailed"
```

## 📝 **Best Practices**

### **1. Test Naming**

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedResult()
{
    // Arrange
    // Act
    // Assert
}
```

### **2. Test Structure**

- **Arrange**: Setup test data và conditions
- **Act**: Execute method under test
- **Assert**: Verify results

### **3. Test Isolation**

- Mỗi test độc lập với nhau
- Sử dụng in-memory database
- Cleanup sau mỗi test

### **4. Assertions**

- Sử dụng FluentAssertions cho readable assertions
- Test cả success và failure cases
- Verify side effects (database changes, email sending)

## 🚨 **Troubleshooting**

### **Common Issues**

#### **1. Database Connection Errors**

```bash
# Ensure in-memory database is used
dotnet test --environment "Testing"
```

#### **2. Mock Service Issues**

```csharp
// Verify mock was called
MockEmailService.Verify(x => x.GuiEmailXacThucAsync(
    It.IsAny<string>(),
    It.IsAny<string>(),
    It.IsAny<string>()), Times.Once);
```

#### **3. Async Test Issues**

```csharp
// Always use async/await
[Fact]
public async Task TestMethod_ShouldWork()
{
    var result = await service.MethodAsync();
    result.Should().NotBeNull();
}
```

## 📚 **References**

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions](https://fluentassertions.com/)
- [Moq Documentation](https://github.com/moq/moq4)
- [ASP.NET Core Testing](https://docs.microsoft.com/en-us/aspnet/core/test/)

## 🤝 **Contributing**

1. Viết test cho mọi feature mới
2. Đảm bảo test coverage > 80%
3. Follow naming conventions
4. Update documentation khi cần

---

**Lưu ý**: Tests này sử dụng in-memory database và mock services để đảm bảo test isolation và không ảnh hưởng đến production data.
