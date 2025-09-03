# 📚 Hướng Dẫn Cài Đặt và Sử Dụng DNU Resource Booker

## 🎯 Mục Lục

1. [Yêu Cầu Hệ Thống](#yêu-cầu-hệ-thống)
2. [Cài Đặt Môi Trường](#cài-đặt-môi-trường)
3. [Clone và Cài Đặt Dự Án](#clone-và-cài-đặt-dự-án)
4. [Cấu Hình Database](#cấu-hình-database)
5. [Chạy Dự Án](#chạy-dự-án)
6. [Hướng Dẫn Sử Dụng](#hướng-dẫn-sử-dụng)
7. [Troubleshooting](#troubleshooting)
8. [Deployment](#deployment)

---

## 💻 Yêu Cầu Hệ Thống

### Phần Mềm Bắt Buộc

- **Windows 10/11** hoặc **macOS 10.15+** hoặc **Ubuntu 20.04+**
- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **SQL Server 2019+** hoặc **SQL Server Express** - [Download](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- **Git** - [Download](https://git-scm.com/downloads)

### Phần Mềm Khuyến Nghị

- **Visual Studio 2022** (Community/Professional/Enterprise) - [Download](https://visualstudio.microsoft.com/downloads/)
- **Visual Studio Code** với C# extension - [Download](https://code.visualstudio.com/)
- **SQL Server Management Studio (SSMS)** - [Download](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

### Yêu Cầu Phần Cứng

- **RAM**: Tối thiểu 8GB, khuyến nghị 16GB
- **Storage**: Tối thiểu 10GB trống
- **CPU**: Intel i5/AMD Ryzen 5 trở lên

---

## 🛠️ Cài Đặt Môi Trường

### 1. Cài Đặt .NET 9.0 SDK

#### Windows

```bash
# Tải và cài đặt từ Microsoft
# https://dotnet.microsoft.com/download/dotnet/9.0

# Kiểm tra cài đặt
dotnet --version
```

#### macOS

```bash
# Sử dụng Homebrew
brew install dotnet

# Hoặc tải trực tiếp từ Microsoft
# https://dotnet.microsoft.com/download/dotnet/9.0

# Kiểm tra cài đặt
dotnet --version
```

#### Ubuntu/Debian

```bash
# Thêm Microsoft package repository
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb

# Cài đặt .NET SDK
sudo apt-get update
sudo apt-get install -y apt-transport-https
sudo apt-get install -y dotnet-sdk-9.0

# Kiểm tra cài đặt
dotnet --version
```

### 2. Cài Đặt SQL Server

#### Windows

```bash
# Tải SQL Server Express từ Microsoft
# https://www.microsoft.com/en-us/sql-server/sql-server-downloads

# Cài đặt với cấu hình mặc định
# Ghi nhớ password cho sa account
```

#### Docker (Khuyến nghị cho Development)

```bash
# Cài đặt Docker Desktop
# https://www.docker.com/products/docker-desktop

# Chạy SQL Server container
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name sqlserver --hostname sqlserver \
  -d mcr.microsoft.com/mssql/server:2019-latest
```

### 3. Cài Đặt Git

```bash
# Windows - Tải từ https://git-scm.com/downloads
# macOS
brew install git

# Ubuntu
sudo apt-get install git

# Kiểm tra cài đặt
git --version
```

---

## 📥 Clone và Cài Đặt Dự Án

### 1. Clone Repository

```bash
# Clone dự án
git clone https://github.com/your-username/DNU_Resource_Booker.git
cd DNU_Resource_Booker

# Kiểm tra cấu trúc thư mục
ls -la
```

### 2. Cài Đặt Dependencies

#### Backend

```bash
cd BackEnd/DNUResourceBooker.API

# Restore NuGet packages
dotnet restore

# Kiểm tra build
dotnet build

# Kiểm tra có lỗi gì không
dotnet build --verbosity normal
```

#### Frontend

```bash
cd FrontEnd

# Restore packages
dotnet restore

# Build project
dotnet build
```

---

## 🗄️ Cấu Hình Database

### 1. Cập Nhật Connection String

#### Backend

```bash
# Mở file BackEnd/DNUResourceBooker.API/appsettings.json
# Cập nhật connection string

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DNUResourceBooker;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;"
  }
}
```

#### Frontend

```bash
# Mở file FrontEnd/appsettings.json
# Cập nhật API base URL

{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7287"
  }
}
```

### 2. Tạo Database và Chạy Migrations

```bash
cd BackEnd/DNUResourceBooker.API

# Tạo database
dotnet ef database update

# Hoặc tạo database mới
dotnet ef database drop --force
dotnet ef database update
```

### 3. Kiểm Tra Database

```bash
# Kết nối SQL Server
sqlcmd -S localhost -U sa -P YourStrong@Passw0rd

# Kiểm tra database
SELECT name FROM sys.databases;
GO

USE DNUResourceBooker;
GO

SELECT * FROM VaiTros;
GO
```

---

## 🚀 Chạy Dự Án

### 1. Chạy Backend API

```bash
cd BackEnd/DNUResourceBooker.API

# Chạy dự án
dotnet run

# Hoặc chạy với profile cụ thể
dotnet run --environment Development

# Kiểm tra API
# Mở browser: https://localhost:7287
# Swagger UI sẽ hiển thị
```

### 2. Chạy Frontend

```bash
cd FrontEnd

# Chạy dự án
dotnet run

# Hoặc chạy với profile cụ thể
dotnet run --environment Development

# Kiểm tra website
# Mở browser: https://localhost:5001
```

### 3. Chạy Cả Hai Cùng Lúc

```bash
# Terminal 1 - Backend
cd BackEnd/DNUResourceBooker.API
dotnet run

# Terminal 2 - Frontend
cd FrontEnd
dotnet run
```

---

## 📖 Hướng Dẫn Sử Dụng

### 1. Truy Cập Hệ Thống

#### Lần Đầu Sử Dụng

1. **Mở browser**: https://localhost:5001
2. **Đăng ký tài khoản mới** hoặc sử dụng tài khoản mẫu:
   - **Admin**: admin@dnu.edu.vn / Admin@123
   - **User**: sinhvien@dnu.edu.vn / SinhVien@123

#### Đăng Nhập

1. Click **"Đăng nhập"** trên menu
2. Nhập **Email** và **Mật khẩu**
3. Click **"Đăng nhập"**

### 2. Sử Dụng Cho Người Dùng Thường

#### Tìm Kiếm Tài Nguyên

1. Vào **"Tài Nguyên"** trên menu
2. Sử dụng **bộ lọc** để tìm kiếm:
   - Loại tài nguyên
   - Vị trí
   - Sức chứa
   - Trạng thái
3. Click vào tài nguyên để xem chi tiết

#### Đặt Chỗ Tài Nguyên

1. Chọn tài nguyên muốn đặt
2. Click **"Đặt chỗ"**
3. Chọn **ngày và giờ** từ lịch
4. Nhập **mục đích sử dụng**
5. Click **"Xác nhận đặt chỗ"**

#### Quản Lý Đặt Chỗ Cá Nhân

1. Vào **"Đặt Chỗ"** > **"Lịch Sử"**
2. Xem danh sách đặt chỗ:
   - Đang chờ duyệt
   - Đã được duyệt
   - Đã hoàn thành
   - Đã hủy
3. Click **"Hủy"** để hủy đặt chỗ (nếu còn thời gian)

### 3. Sử Dụng Cho Quản Trị Viên

#### Dashboard

1. Đăng nhập với tài khoản **Admin**
2. Truy cập **"Admin"** > **"Dashboard"**
3. Xem thống kê tổng quan:
   - Tổng số tài nguyên
   - Tổng số đặt chỗ
   - Tổng số người dùng
   - Biểu đồ sử dụng

#### Quản Lý Tài Nguyên

1. Vào **"Admin"** > **"Tài Nguyên"**
2. **Thêm mới**:
   - Click **"Thêm Tài Nguyên"**
   - Nhập thông tin: tên, mô tả, vị trí, sức chứa
   - Upload ảnh minh họa
   - Click **"Lưu"**
3. **Chỉnh sửa**: Click **"Sửa"** trên tài nguyên
4. **Xóa**: Click **"Xóa"** và xác nhận

#### Quản Lý Đặt Chỗ

1. Vào **"Admin"** > **"Đặt Chỗ"**
2. Xem danh sách tất cả đặt chỗ
3. **Duyệt đặt chỗ**:
   - Click **"Duyệt"** hoặc **"Từ chối"**
   - Nhập ghi chú (nếu cần)
   - Click **"Xác nhận"**
4. **Hủy đặt chỗ**: Click **"Hủy"** và xác nhận

#### Quản Lý Người Dùng

1. Vào **"Admin"** > **"Người Dùng"**
2. Xem danh sách tất cả người dùng
3. **Thay đổi vai trò**:
   - Click **"Sửa"** trên người dùng
   - Chọn vai trò mới
   - Click **"Lưu"**
4. **Khóa/Mở khóa tài khoản**:
   - Click **"Khóa"** hoặc **"Mở khóa"**

### 4. Tính Năng Nâng Cao

#### Xuất Báo Cáo

1. Vào **"Admin"** > **"Báo Cáo"**
2. Chọn loại báo cáo:
   - Sử dụng tài nguyên theo thời gian
   - Thống kê đặt chỗ theo ngày
   - Báo cáo người dùng mới
3. Chọn khoảng thời gian
4. Click **"Xuất Excel"** hoặc **"Xuất PDF"**

#### Cài Đặt Hệ Thống

1. Vào **"Admin"** > **"Cài Đặt"**
2. Cập nhật các thông số:
   - Thời gian đặt chỗ tối đa
   - Số lượt đặt chỗ mỗi người/ngày
   - Cài đặt email
   - Cài đặt thông báo

---

## 🔧 Troubleshooting

### Lỗi Thường Gặp

#### 1. Lỗi Database Connection

```bash
# Kiểm tra SQL Server có chạy không
# Windows: Services > SQL Server
# Docker: docker ps

# Kiểm tra connection string
# Đảm bảo password đúng
# Đảm bảo port 1433 mở
```

#### 2. Lỗi Build

```bash
# Xóa thư mục obj và bin
rm -rf obj bin

# Restore packages
dotnet restore

# Build lại
dotnet build
```

#### 3. Lỗi Port Đã Sử Dụng

```bash
# Kiểm tra port nào đang sử dụng
netstat -ano | findstr :5001
netstat -ano | findstr :7287

# Kill process nếu cần
taskkill /PID <PID> /F
```

#### 4. Lỗi Migration

```bash
# Xóa database cũ
dotnet ef database drop --force

# Tạo migration mới
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### Log Files

```bash
# Backend logs
BackEnd/DNUResourceBooker.API/Logs/

# Frontend logs
FrontEnd/Logs/

# Kiểm tra log để debug
tail -f Logs/app.log
```

---

## 🚀 Deployment

### 1. Production Build

#### Backend

```bash
cd BackEnd/DNUResourceBooker.API

# Build release
dotnet publish -c Release -o ./publish

# Kiểm tra output
ls -la ./publish
```

#### Frontend

```bash
cd FrontEnd

# Build release
dotnet publish -c Release -o ./publish

# Kiểm tra output
ls -la ./publish
```

### 2. IIS Deployment (Windows)

#### Cài Đặt IIS

```bash
# Windows Features > Internet Information Services
# ASP.NET Core Hosting Bundle
```

#### Deploy

```bash
# Copy files từ publish folder vào IIS site
# Cấu hình web.config
# Cấu hình connection string
```

### 3. Docker Deployment

#### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["DNUResourceBooker.API/DNUResourceBooker.API.csproj", "DNUResourceBooker.API/"]
RUN dotnet restore "DNUResourceBooker.API/DNUResourceBooker.API.csproj"
COPY . .
WORKDIR "/src/DNUResourceBooker.API"
RUN dotnet build "DNUResourceBooker.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DNUResourceBooker.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DNUResourceBooker.API.dll"]
```

#### Docker Compose

```yaml
version: "3.8"
services:
  api:
    build: ./BackEnd/DNUResourceBooker.API
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=db;Database=DNUResourceBooker;User Id=sa;Password=YourStrong@Passw0rd;
    depends_on:
      - db

  web:
    build: ./FrontEnd
    ports:
      - "5001:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ApiSettings__BaseUrl=http://api:5000
    depends_on:
      - api

  db:
    image: mcr.microsoft.com/mssql/server:2019-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Passw0rd
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql

volumes:
  sqlserver_data:
```

### 4. Environment Variables

#### Production

```bash
# Backend
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Server=prod-server;Database=DNUResourceBooker;User Id=prod-user;Password=prod-password;
JwtSettings__SecretKey=your-super-secret-key-here
JwtSettings__Issuer=https://your-domain.com
JwtSettings__Audience=https://your-domain.com

# Frontend
ASPNETCORE_ENVIRONMENT=Production
ApiSettings__BaseUrl=https://api.your-domain.com
```

---

## 📚 Tài Liệu Bổ Sung

### API Documentation

- **Swagger UI**: https://localhost:7287 (Development)
- **Postman Collection**: `BackEnd/DNUResourceBooker.API/ALL_API_TESTS.http`

### Database Schema

- **Migrations**: `BackEnd/DNUResourceBooker.API/Migrations/`
- **Context**: `BackEnd/DNUResourceBooker.API/Data/DNUContext.cs`

### Code Structure

- **Controllers**: `BackEnd/DNUResourceBooker.API/Controllers/`
- **Services**: `BackEnd/DNUResourceBooker.API/Services/`
- **Models**: `BackEnd/DNUResourceBooker.API/Models/`

---

## 🆘 Hỗ Trợ

### Khi Gặp Vấn Đề

1. **Kiểm tra log files** trong thư mục Logs
2. **Xem console output** khi chạy dự án
3. **Kiểm tra database connection**
4. **Verify configuration files**

### Liên Hệ Hỗ Trợ

- **Email**: booker@dainam.edu.vn
- **GitHub Issues**: Tạo issue trên repository
- **Documentation**: Kiểm tra README.md và INSTALLATION.md

---

_Hướng dẫn này được cập nhật lần cuối: Tháng 12/2024_
