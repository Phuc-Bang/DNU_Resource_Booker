# DNU Resource Booker - Test Suite

Bộ test cases đầy đủ cho hệ thống DNU Resource Booker, bao gồm cả backend API và frontend MVC.

## 📋 **Tổng quan**

Dự án test được thiết kế để đảm bảo chất lượng và độ tin cậy của hệ thống với:

- **Unit Tests**: Test các service layer và business logic
- **Controller Tests**: Test các API endpoints và MVC controllers
- **Integration Tests**: Test toàn bộ workflow của hệ thống
- **Test Infrastructure**: Setup database in-memory và mock services

## 🏗️ **Cấu trúc Test**

```
Tests/
├── Backend.Tests/                    # Backend API Tests
│   ├── DNUResourceBooker.API.Tests.csproj
│   ├── TestBase.cs                   # Base class cho tests
│   ├── Services/                     # Unit tests cho services
│   │   ├── NguoiDungServiceTests.cs
│   │   ├── TaiNguyenServiceTests.cs
│   │   └── LichTaiNguyenServiceTests.cs
│   ├── Controllers/                  # Controller tests
│   │   └── AuthControllerTests.cs
│   ├── Integration/                  # Integration tests
│   │   └── ApiIntegrationTests.cs
│   └── README.md                     # Backend test docs
├── Frontend.Tests/                   # Frontend MVC Tests
│   ├── DNUResourceBooker.Web.Tests.csproj
│   ├── Controllers/                  # MVC controller tests
│   │   └── HomeControllerTests.cs
│   └── README.md                     # Frontend test docs
├── run-tests.ps1                     # PowerShell test runner
├── run-tests.sh                      # Bash test runner
└── README.md                         # Hướng dẫn này
```

## 🚀 **Chạy Tests**

### **1. Sử dụng Scripts (Khuyến nghị)**

#### **Windows (PowerShell)**

```powershell
# Chạy tất cả tests
.\Tests\run-tests.ps1

# Chạy chỉ backend tests
.\Tests\run-tests.ps1 -TestType backend

# Chạy với coverage
.\Tests\run-tests.ps1 -Coverage

# Chạy với verbose output
.\Tests\run-tests.ps1 -Verbose

# Xem help
.\Tests\run-tests.ps1 -Help
```

#### **Linux/Mac (Bash)**

```bash
# Chạy tất cả tests
./Tests/run-tests.sh

# Chạy chỉ backend tests
./Tests/run-tests.sh -t backend

# Chạy với coverage
./Tests/run-tests.sh -c

# Chạy với verbose output
./Tests/run-tests.sh -v

# Xem help
./Tests/run-tests.sh -h
```

### **2. Sử dụng dotnet CLI**

#### **Chạy tất cả tests**

```bash
# Backend tests
cd Tests/Backend.Tests
dotnet test

# Frontend tests
cd Tests/Frontend.Tests
dotnet test
```

#### **Chạy tests với coverage**

```bash
# Backend tests với coverage
cd Tests/Backend.Tests
dotnet test --collect:"XPlat Code Coverage"

# Frontend tests với coverage
cd Tests/Frontend.Tests
dotnet test --collect:"XPlat Code Coverage"
```

#### **Chạy tests cụ thể**

```bash
# Chạy test class cụ thể
dotnet test --filter "FullyQualifiedName~NguoiDungServiceTests"

# Chạy test method cụ thể
dotnet test --filter "FullyQualifiedName~DangKyAsync_WithValidData_ShouldSucceed"
```

## 📊 **Test Categories**

### **1. Backend Tests**

#### **Unit Tests (Services)**

- **NguoiDungServiceTests**: 10 test cases

  - Đăng ký, đăng nhập, xác thực email
  - Quản lý thông tin người dùng
  - Đổi mật khẩu, quên mật khẩu

- **TaiNguyenServiceTests**: 12 test cases

  - CRUD operations cho tài nguyên
  - Tìm kiếm và lọc tài nguyên
  - Quản lý loại tài nguyên

- **LichTaiNguyenServiceTests**: 10 test cases
  - Đặt chỗ, hủy chỗ, duyệt chỗ
  - Kiểm tra xung đột thời gian
  - Quản lý lịch khả dụng

#### **Controller Tests**

- **AuthControllerTests**: 8 test cases
  - Test tất cả authentication endpoints
  - Verify HTTP status codes
  - Test error scenarios

#### **Integration Tests**

- **ApiIntegrationTests**: 10 test cases
  - Test toàn bộ API workflow
  - Test authentication flow
  - Test database operations

### **2. Frontend Tests**

#### **Controller Tests**

- **HomeControllerTests**: 3 test cases
  - Test các action methods
  - Verify view returns

## 🔧 **Test Infrastructure**

### **TestBase Class**

```csharp
public abstract class TestBase : IDisposable
{
    protected DNUContext Context { get; private set; }
    protected IServiceProvider ServiceProvider { get; private set; }
    protected Mock<IEmailService> MockEmailService { get; private set; }
    protected Mock<IJwtService> MockJwtService { get; private set; }

    // Setup in-memory database
    // Mock services
    // Helper methods
}
```

### **Test Data Management**

- **Seed Data**: Tự động tạo test data
- **Helper Methods**: Tạo users, resources, bookings
- **Cleanup**: Tự động cleanup sau mỗi test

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
reportgenerator -reports:./coverage/*/coverage.cobertura.xml -targetdir:./coverage/report
```

## 🐛 **Debugging Tests**

### **Visual Studio**

1. Set breakpoints trong test methods
2. Right-click test → Debug
3. Use Test Explorer để debug

### **VS Code**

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

### **Command Line**

```bash
dotnet test --logger "console;verbosity=detailed"
```

## 📝 **Best Practices**

### **1. Test Naming Convention**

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
- **Assert**: Verify results với FluentAssertions

### **3. Test Isolation**

- Mỗi test độc lập với nhau
- Sử dụng in-memory database
- Automatic cleanup

### **4. Assertions**

```csharp
// Sử dụng FluentAssertions
result.Should().NotBeNull();
result.ThanhCong.Should().BeTrue();
result.DuLieu.Should().Contain(x => x.Email == "test@dnu.edu.vn");
```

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

## 📚 **Dependencies**

### **Test Frameworks**

- **xUnit**: Testing framework
- **FluentAssertions**: Readable assertions
- **Moq**: Mocking framework
- **Microsoft.AspNetCore.Mvc.Testing**: Integration testing

### **Coverage Tools**

- **coverlet.collector**: Code coverage collection
- **ReportGenerator**: Coverage report generation

## 🤝 **Contributing**

### **Guidelines**

1. Viết test cho mọi feature mới
2. Đảm bảo test coverage > 80%
3. Follow naming conventions
4. Update documentation khi cần

### **Adding New Tests**

1. Tạo test class trong thư mục phù hợp
2. Inherit từ TestBase nếu cần
3. Follow naming convention
4. Add test cases cho success và failure scenarios

## 📊 **Test Statistics**

### **Current Coverage**

- **Backend Services**: ~85%
- **Backend Controllers**: ~80%
- **Integration Tests**: ~70%
- **Frontend Controllers**: ~60%

### **Test Count**

- **Total Tests**: ~50+
- **Unit Tests**: ~35
- **Integration Tests**: ~10
- **Controller Tests**: ~5

---

**Lưu ý**: Tests này sử dụng in-memory database và mock services để đảm bảo test isolation và không ảnh hưởng đến production data.

# Hướng dẫn kiểm thử DNU Resource Booker

## Chạy toàn bộ test tự động

### Windows

```powershell
./run-tests.ps1
```

### Linux/Mac

```bash
chmod +x run-tests.sh
./run-tests.sh
```

## Kiểm tra kết quả test

- Kết quả chi tiết lưu tại thư mục `TestResults/`.
- Xem file `.trx` bằng Visual Studio hoặc công cụ đọc log test.

## Sinh báo cáo coverage (đo độ bao phủ mã nguồn)

### 1. Cài đặt coverlet (nếu chưa có)

```
dotnet tool install --global coverlet.console
```

### 2. Chạy test và sinh coverage cho backend

```
dotnet test ../BackEnd/DNUResourceBooker.API/DNUResourceBooker.API.csproj /p:CollectCoverage=true /p:CoverletOutput=./TestResults/coverage/ /p:CoverletOutputFormat=lcov
```

### 3. Đọc báo cáo coverage

- Sử dụng [ReportGenerator](https://github.com/danielpalme/ReportGenerator) để chuyển file lcov thành HTML:

```
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:./TestResults/coverage/coverage.info -targetdir:./TestResults/coverage-report -reporttypes:Html
```

- Mở file `./TestResults/coverage-report/index.html` để xem báo cáo trực quan.

### 4. Khuyến nghị

- Đảm bảo coverage >= 80% cho business logic/service/controller.
- Bổ sung test cho các nhánh chưa được cover (màu đỏ/vàng trong báo cáo).

## Best Practices

- Viết test cho mọi business logic, controller, edge case, error.
- Đảm bảo test chạy pass trước khi merge code.

## Troubleshooting

- Nếu test fail, kiểm tra lại cấu hình database, migration, seed data.
- Đảm bảo đã cài đặt .NET SDK >= 7.0.

## Test Summary

- Đã có unit test cho service, controller chính, integration test, HTTP test mẫu.
- Có thể mở rộng thêm test cho các controller khác, edge case, performance.
