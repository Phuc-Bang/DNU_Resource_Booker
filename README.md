# 🏫 DNU Resource Booker

## 📋 Mô Tả Tổng Quan

**DNU Resource Booker** là hệ thống đặt phòng/thiết bị trực tuyến cho Đại học Đại Nam, cho phép sinh viên, cán bộ và giảng viên tìm kiếm, đặt lịch sử dụng các tài nguyên dùng chung của trường như phòng học, phòng họp, phòng thí nghiệm, máy chiếu, laptop...

## 🎯 Tính Năng Chính

### 👥 Người Dùng Thường

- **Đăng ký/Đăng nhập** với xác thực email
- **Tìm kiếm tài nguyên** theo tên, vị trí, loại
- **Đặt chỗ tài nguyên** với lịch trực quan
- **Quản lý đặt chỗ** cá nhân (xem, hủy)
- **Quản lý tài khoản** và profile

### 🔧 Quản Trị Viên

- **Dashboard** với thống kê tổng quan
- **Quản lý tài nguyên** (thêm, sửa, xóa)
- **Quản lý đặt chỗ** (duyệt, từ chối, hủy)
- **Quản lý người dùng** và phân quyền
- **Báo cáo** và xuất dữ liệu
- **Cài đặt hệ thống**

## 🏗️ Kiến Trúc Hệ Thống

### Backend

- **Framework**: ASP.NET Core 9.0 Web API
- **Database**: Microsoft SQL Server với Entity Framework Core
- **Authentication**: JWT Bearer Token
- **Architecture**: Clean Architecture với Repository Pattern

### Frontend

- **Framework**: ASP.NET Core 9.0 MVC
- **Styling**: Tailwind CSS với theme DNU
- **Icons**: FontAwesome 6.4.0
- **Responsive**: Tương thích mọi thiết bị

## 📊 Cơ Sở Dữ Liệu

### Các Bảng Chính

- **Users** - Thông tin người dùng và phân quyền
- **ResourceCategories** - Loại tài nguyên (phòng học, máy chiếu...)
- **Resources** - Tài nguyên cụ thể với thông tin chi tiết
- **Bookings** - Lịch đặt chỗ và trạng thái
- **SystemSettings** - Cài đặt hệ thống

### Tính Năng Database

- **Migrations**: Hệ thống quản lý phiên bản database
- **Seed Data**: Dữ liệu mẫu tự động tạo
- **Relationships**: Quan hệ giữa các bảng được thiết lập đúng
- **Constraints**: Ràng buộc dữ liệu và validation

## 🚀 Tính Năng Nâng Cao

### Bảo Mật

- JWT Authentication với refresh token
- Role-based Authorization (Admin/User)
- Password hashing với BCrypt
- CSRF protection và input validation

### Performance

- Lazy loading và caching
- Optimized database queries
- Image compression và optimization
- Request/Response logging

### User Experience

- Responsive design cho mọi thiết bị
- Loading states và toast notifications
- Form validation real-time
- Accessibility support

## 📱 Giao Diện

### Design System

- **Màu sắc DNU**: Xanh dương (#0c4b75), Vàng (#d4af37)
- **Typography**: Font system nhất quán
- **Components**: Cards, modals, tables, forms
- **Layout**: Grid system responsive

### Responsive Design

- **Desktop**: Tối ưu cho màn hình lớn
- **Tablet**: Giao diện thích ứng
- **Mobile**: Touch-friendly interface

## 🔄 Quy Trình Đặt Chỗ

1. **Tìm kiếm** tài nguyên phù hợp
2. **Chọn thời gian** từ lịch khả dụng
3. **Nhập thông tin** mục đích sử dụng
4. **Gửi yêu cầu** đặt chỗ
5. **Chờ phê duyệt** (nếu cần)
6. **Nhận xác nhận** và sử dụng

## 📈 Trạng Thái Dự Án

### ✅ Đã Hoàn Thành (85%)

- Backend API hoàn chỉnh
- Frontend MVC cơ bản
- Database design và migrations
- Authentication và authorization
- CRUD operations cho tất cả entities
- Basic business logic

### ⚠️ Cần Bổ Sung (15%)

- Giao diện lịch trực quan
- Hệ thống thông báo real-time
- Mobile optimization nâng cao
- Advanced reporting và analytics
- Real-time updates

## 🛠️ Công Nghệ Sử Dụng

### Backend

- **.NET 9.0** - Framework chính
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **JWT** - Authentication
- **Swagger** - API Documentation

### Frontend

- **ASP.NET Core MVC** - Web framework
- **Tailwind CSS** - Styling framework
- **FontAwesome** - Icon library
- **JavaScript** - Client-side logic

### DevOps

- **Git** - Version control
- **GitHub** - Repository hosting
- **Entity Framework Migrations** - Database versioning

## 📚 Tài Liệu

- [Hướng Dẫn Cài Đặt](./INSTALLATION.md) - Chi tiết cách cài đặt và chạy dự án
- [API Documentation](./API_DOCS.md) - Tài liệu API endpoints
- [Database Schema](./DATABASE.md) - Cấu trúc cơ sở dữ liệu
- [User Guide](./USER_GUIDE.md) - Hướng dẫn sử dụng

## 🤝 Đóng Góp

### Yêu Cầu

- .NET 9.0 SDK
- SQL Server 2019+
- Visual Studio 2022 hoặc VS Code
- Git

### Quy Trình

1. Fork repository
2. Tạo feature branch
3. Commit changes
4. Push to branch
5. Create Pull Request

## 📞 Liên Hệ

- **Email**: nguyenphucbang65@gmail.com
- **Phone**: (03) 6969 4534 
- **Address**: Số 1, Phố Xốm, Hà ĐôngĐông, Hà Nội
- **Website**: [www.dainam.edu.vn](https://www.dainam.edu.vn)

## 📄 License
© 2025 Trường Đại học Đại Nam - Bản quyền thuộc về Trường Đại học Đại Nam

---

_Dự án được phát triển bởi đội ngũ sinh viên và giảng viên Khoa Công nghệ Thông tin - Đại học Đại Nam_
