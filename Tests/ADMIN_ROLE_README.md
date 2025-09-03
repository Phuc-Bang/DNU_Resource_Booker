# 🛡️ Admin Role Testing Guide

## 📋 Tổng quan

Hướng dẫn test role admin trong hệ thống DNU Resource Booker.

## 🎯 Mục tiêu

Kiểm tra các chức năng đặc quyền của admin:

- Quản lý tài nguyên (CRUD)
- Duyệt/từ chối lịch đặt
- Quản lý người dùng
- Xem báo cáo
- Quản lý hệ thống

## 🔐 Admin Account

### Tài khoản mẫu:

```
Email: admin@dnu.edu.vn
Password: Admin@123
```

### Tài khoản user thường:

```
Email: sinhvien@dnu.edu.vn
Password: SinhVien@123
```

## 📁 Files Test

### 1. `Admin_API_Tests.http` - Test đầy đủ

- 13 sections với tất cả admin endpoints
- Test scenarios chi tiết
- Performance tests
- Error handling

### 2. `Admin_Role_Test_Simple.http` - Test đơn giản

- Test cơ bản cho admin role
- Dễ sử dụng
- Hướng dẫn từng bước

## 🧪 Test Scenarios

### Scenario 1: Admin Resource Management

```http
### 1. Đăng nhập admin
POST http://localhost:5287/api/Auth/dang-nhap
Content-Type: application/json

{
  "email": "admin@dnu.edu.vn",
  "matKhau": "Admin@123"
}

### 2. Tạo tài nguyên mới
POST http://localhost:5287/api/TaiNguyen
Content-Type: application/json
Authorization: Bearer {{adminToken}}

{
  "tenTaiNguyen": "Phòng Admin Test",
  "moTa": "Phòng test",
  "viTri": "Tòa Test",
  "sucChua": 30,
  "loaiTaiNguyenId": 1
}
```

### Scenario 2: Admin Booking Management

```http
### 1. Duyệt lịch đặt
POST http://localhost:5287/api/DatCho/1/duyet
Content-Type: application/json
Authorization: Bearer {{adminToken}}

{
  "trangThaiDatCho": "Approved",
  "ghiChu": "Đã duyệt"
}

### 2. Từ chối lịch đặt
POST http://localhost:5287/api/DatCho/2/duyet
Content-Type: application/json
Authorization: Bearer {{adminToken}}

{
  "trangThaiDatCho": "Rejected",
  "ghiChu": "Từ chối"
}
```

### Scenario 3: Admin User Management

```http
### 1. Xem danh sách người dùng
GET http://localhost:5287/api/NguoiDung/danh-sach
Authorization: Bearer {{adminToken}}

### 2. Khóa tài khoản
POST http://localhost:5287/api/NguoiDung/2/trang-thai
Content-Type: application/json
Authorization: Bearer {{adminToken}}

{
  "trangThaiHoatDong": false,
  "lyDo": "Vi phạm"
}
```

## 🔍 Admin Endpoints

### Resource Management (Admin only)

- `POST /api/TaiNguyen` - Tạo tài nguyên
- `PUT /api/TaiNguyen/{id}` - Cập nhật tài nguyên
- `DELETE /api/TaiNguyen/{id}` - Xóa tài nguyên

### Booking Management (Admin only)

- `POST /api/DatCho/{id}/duyet` - Duyệt/từ chối lịch đặt
- `GET /api/DatCho` - Xem tất cả lịch đặt

### User Management (Admin only)

- `GET /api/NguoiDung/danh-sach` - Danh sách người dùng
- `GET /api/NguoiDung/{id}` - Thông tin người dùng
- `POST /api/NguoiDung/{id}/trang-thai` - Khóa/mở khóa tài khoản

### Reports (Admin only)

- `GET /api/BaoCao/su-dung-tai-nguyen` - Báo cáo sử dụng
- `GET /api/BaoCao/dat-cho-theo-thoi-gian` - Báo cáo đặt chỗ
- `GET /api/BaoCao/nguoi-dung-tich-cuc` - Báo cáo người dùng

## 🚫 Permission Tests

### Test User không thể truy cập admin endpoints:

```http
### Expected: 403 Forbidden
POST http://localhost:5287/api/TaiNguyen
Content-Type: application/json
Authorization: Bearer {{userToken}}

{
  "tenTaiNguyen": "Test",
  "moTa": "Test"
}
```

### Test không có authentication:

```http
### Expected: 401 Unauthorized
GET http://localhost:5287/api/NguoiDung/danh-sach
```

## 📊 Expected Responses

### Admin Success Response:

```json
{
  "thanhCong": true,
  "thongBao": "Success",
  "duLieu": { ... },
  "loi": []
}
```

### User Forbidden Response:

```json
{
  "thanhCong": false,
  "thongBao": "Access denied",
  "duLieu": null,
  "loi": ["Insufficient permissions"]
}
```

### Unauthorized Response:

```json
{
  "thanhCong": false,
  "thongBao": "Unauthorized",
  "duLieu": null,
  "loi": ["Invalid token"]
}
```

## 🔧 Cách sử dụng

### Bước 1: Chuẩn bị

```bash
# Đảm bảo backend đang chạy
cd BackEnd/DNUResourceBooker.API
dotnet run

# Cài đặt REST Client extension trong VS Code
code --install-extension humao.rest-client
```

### Bước 2: Đăng nhập lấy token

1. Mở file `Admin_Role_Test_Simple.http`
2. Chạy request đăng nhập admin
3. Copy token từ response
4. Thay thế `YOUR_ADMIN_TOKEN_HERE` bằng token thật

### Bước 3: Test admin endpoints

1. Chạy các request admin
2. Kiểm tra response thành công
3. Test permission denial

### Bước 4: So sánh với user

1. Đăng nhập user thường
2. Test các endpoint bị hạn chế
3. Kiểm tra response 403 Forbidden

## ⚠️ Troubleshooting

### Database Issues:

```bash
# Chạy migration
dotnet ef database update

# Kiểm tra connection string
# Xem file appsettings.json
```

### Authentication Issues:

- Kiểm tra JWT configuration
- Xem logs của application
- Kiểm tra token format

### Permission Issues:

- Kiểm tra role trong database
- Xem authorization policies
- Kiểm tra JWT claims

## 🎯 Best Practices

### 1. Security Testing

- Test với token không hợp lệ
- Test với token hết hạn
- Test với user role thay vì admin

### 2. Authorization Testing

- Test tất cả admin endpoints
- Test permission denial
- Test role-based access control

### 3. Error Handling

- Test với invalid data
- Test với missing permissions
- Test với server errors

## 📞 Support

### Nếu gặp vấn đề:

1. Kiểm tra database connection
2. Xem logs của application
3. Kiểm tra JWT configuration
4. Xem authorization policies
5. Liên hệ team development

### Resources:

- [HTTP Tests README](HTTP_TESTS_README.md)
- [Quick Start Guide](QUICK_START.md)
- [API Documentation](../Docs/)
- [Project Roadmap](../ROADMAP.md)

---

**🛡️ Chúc bạn test admin role thành công!**
