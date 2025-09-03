# DNU Resource Booker - Frontend

## Tổng quan

DNU Resource Booker là hệ thống đặt tài nguyên trực tuyến cho sinh viên và giảng viên Đại học Đại Nam. Dự án sử dụng ASP.NET Core MVC với giao diện hiện đại được xây dựng bằng Tailwind CSS và FontAwesome.

## Công nghệ sử dụng

- **Backend**: ASP.NET Core 9.0 MVC
- **Frontend**: Tailwind CSS, FontAwesome 6.4.0
- **Database**: Entity Framework Core với SQL Server
- **Authentication**: JWT Token
- **Email Service**: SMTP

## Cấu trúc dự án

### Controllers

- `HomeController` - Trang chủ, Dashboard, Thống kê, Hỗ trợ, FAQ, Tin tức, Thông báo
- `AuthController` - Đăng nhập, Đăng ký, Xác thực email, Quên mật khẩu
- `TaiNguyenController` - Quản lý tài nguyên (CRUD, Admin, Báo cáo)
- `DatChoController` - Quản lý đặt chỗ (CRUD, Admin, Lịch sử, Xuất báo cáo)
- `ProfileController` - Quản lý tài khoản người dùng
- `AdminController` - Quản lý hệ thống (Cài đặt, Người dùng)

### Views

#### Home

- `Index.cshtml` - Trang chủ với quick actions
- `Dashboard.cshtml` - Dashboard admin với thống kê và biểu đồ
- `Statistics.cshtml` - Trang thống kê chi tiết
- `Help.cshtml` - Trang hỗ trợ người dùng
- `FAQ.cshtml` - Câu hỏi thường gặp
- `News.cshtml` - Tin tức và thông báo
- `Announcements.cshtml` - Thông báo hệ thống

#### Auth

- `Login.cshtml` - Đăng nhập
- `Register.cshtml` - Đăng ký
- `ForgotPassword.cshtml` - Quên mật khẩu
- `ResetPassword.cshtml` - Đặt lại mật khẩu
- `ConfirmEmail.cshtml` - Xác thực email

#### TaiNguyen (Resources)

- `Index.cshtml` - Danh sách tài nguyên
- `ChiTiet.cshtml` - Chi tiết tài nguyên
- `Admin.cshtml` - Quản lý tài nguyên (Admin)
- `Them.cshtml` - Thêm tài nguyên mới
- `Sua.cshtml` - Chỉnh sửa tài nguyên
- `Xoa.cshtml` - Xác nhận xóa tài nguyên
- `Report.cshtml` - Báo cáo sử dụng tài nguyên

#### DatCho (Bookings)

- `Index.cshtml` - Đặt chỗ tài nguyên
- `LichSu.cshtml` - Lịch sử đặt chỗ
- `ChiTiet.cshtml` - Chi tiết đặt chỗ
- `Admin.cshtml` - Quản lý đặt chỗ (Admin)
- `Export.cshtml` - Xuất báo cáo đặt chỗ

#### Profile

- `Index.cshtml` - Thông tin tài khoản
- `ChinhSua.cshtml` - Chỉnh sửa thông tin
- `DoiMatKhau.cshtml` - Đổi mật khẩu
- `LichSuHoatDong.cshtml` - Lịch sử hoạt động
- `XacThucEmail.cshtml` - Xác thực email
- `QuenMatKhau.cshtml` - Quên mật khẩu
- `DatLaiMatKhau.cshtml` - Đặt lại mật khẩu

#### Admin

- `Settings.cshtml` - Cài đặt hệ thống
- `Users.cshtml` - Quản lý người dùng

#### Shared

- `_Layout.cshtml` - Layout chính
- `_ValidationScriptsPartial.cshtml` - Script validation
- `Success.cshtml` - Trang thành công
- `Error.cshtml` - Trang lỗi
- `AccessDenied.cshtml` - Trang từ chối truy cập
- `NotFound.cshtml` - Trang không tìm thấy

### Models

- `TaiNguyenModel` - Model tài nguyên
- `DatChoModel` - Model đặt chỗ
- `LoginModel` - Model đăng nhập
- `RegisterModel` - Model đăng ký
- `ProfileModel` - Model tài khoản
- `DatChoCreateModel` - Model tạo đặt chỗ
- `DatLaiMatKhauModel` - Model đặt lại mật khẩu

### Services

- `AuthService` - Dịch vụ xác thực
- `TaiNguyenService` - Dịch vụ tài nguyên
- `DatChoService` - Dịch vụ đặt chỗ
- `ProfileService` - Dịch vụ tài khoản
- `EmailService` - Dịch vụ email

## Tính năng chính

### Người dùng thường

1. **Đăng ký/Đăng nhập** - Hệ thống xác thực JWT
2. **Tìm kiếm tài nguyên** - Tìm kiếm với filters
3. **Đặt chỗ tài nguyên** - Đặt chỗ với calendar view
4. **Quản lý đặt chỗ** - Xem lịch sử, hủy đặt chỗ
5. **Quản lý tài khoản** - Cập nhật thông tin, đổi mật khẩu
6. **Hỗ trợ** - FAQ, hướng dẫn sử dụng

### Admin

1. **Dashboard** - Tổng quan hệ thống với thống kê
2. **Quản lý tài nguyên** - CRUD tài nguyên
3. **Quản lý đặt chỗ** - Duyệt, từ chối đặt chỗ
4. **Quản lý người dùng** - Quản lý tài khoản
5. **Báo cáo** - Xuất báo cáo chi tiết
6. **Cài đặt hệ thống** - Cấu hình hệ thống

## Giao diện

### Thiết kế

- **Responsive Design** - Tương thích mọi thiết bị
- **Modern UI** - Sử dụng Tailwind CSS
- **Consistent Branding** - Màu sắc DNU (xanh dương, vàng)
- **Accessibility** - Hỗ trợ người dùng khuyết tật

### Màu sắc chính

- `dnuBlue`: #0c4b75 (Xanh dương đậm)
- `dnuLightBlue`: #1177b8 (Xanh dương nhạt)
- `dnuGold`: #d4af37 (Vàng)
- `dnuGray`: #f5f7fa (Xám nhạt)
- `dnuText`: #333333 (Đen)

### Components

- **Cards** - Hiển thị thông tin
- **Modals** - Popup dialogs
- **Tables** - Danh sách dữ liệu
- **Forms** - Biểu mẫu nhập liệu
- **Buttons** - Các loại nút khác nhau
- **Status Badges** - Trạng thái
- **Calendar** - Lịch đặt chỗ

## Cài đặt và chạy

### Yêu cầu

- .NET 9.0 SDK
- SQL Server
- Visual Studio 2022 hoặc VS Code

### Cài đặt

1. Clone repository
2. Cập nhật connection string trong `appsettings.json`
3. Chạy migrations: `dotnet ef database update`
4. Chạy dự án: `dotnet run`

### Cấu hình

- **Email Settings** - Cấu hình SMTP trong `appsettings.json`
- **JWT Settings** - Cấu hình JWT trong `appsettings.json`
- **File Upload** - Cấu hình upload ảnh

## Tính năng nâng cao

### Bảo mật

- JWT Authentication
- Role-based Authorization
- Password Hashing
- CSRF Protection
- Input Validation

### Performance

- Lazy Loading
- Caching
- Optimized Queries
- Image Compression

### UX/UI

- Loading States
- Toast Notifications
- Form Validation
- Responsive Design
- Accessibility

## Tương lai

### Tính năng dự kiến

- Mobile App (React Native)
- Real-time Notifications
- Advanced Analytics
- Integration với hệ thống khác
- Multi-language Support

### Cải tiến

- Performance Optimization
- Security Enhancements
- UI/UX Improvements
- Code Refactoring

## Đóng góp

### Guidelines

- Tuân thủ coding standards
- Viết unit tests
- Document code
- Review code

### Quy trình

1. Fork repository
2. Tạo feature branch
3. Commit changes
4. Push to branch
5. Create Pull Request

## Liên hệ

- **Email**: booker@dainam.edu.vn
- **Phone**: (024) 3557 7999
- **Address**: Số 56, Vũ Trọng Phụng, Thanh Xuân, Hà Nội

## License

© 2024 Đại học Đại Nam - Bản quyền thuộc về Trường Đại học Đại Nam
