# HTTP API Test Files

Thư mục này chứa các file để test API của hệ thống DNU Resource Booker.

## 📁 Files

### 1. `DNU_Resource_Booker_API_Tests.http`

File HTTP đầy đủ chứa tất cả các API endpoints với:

- **Authentication**: Đăng ký, đăng nhập, xác thực email, quên mật khẩu
- **Resources**: CRUD operations cho tài nguyên
- **Bookings**: Quản lý đặt chỗ, duyệt đặt chỗ
- **Users**: Quản lý người dùng
- **Reports**: Báo cáo cho admin
- **Error Handling**: Test các trường hợp lỗi
- **Performance**: Load testing

### 2. `Quick_API_Tests.http`

File HTTP đơn giản cho test nhanh:

- Các API cơ bản nhất
- Không cần authentication cho một số endpoints
- Dễ sử dụng cho việc test nhanh

### 3. `Postman_Collection.json`

Collection cho Postman:

- Import vào Postman để test
- Có variables để cấu hình
- Tổ chức theo nhóm chức năng

## 🚀 Cách sử dụng

### Với VS Code REST Client

1. **Cài đặt extension**: REST Client
2. **Mở file .http**: Mở file `Quick_API_Tests.http` hoặc `DNU_Resource_Booker_API_Tests.http`
3. **Chạy test**: Click "Send Request" hoặc Ctrl+Alt+R

```bash
# Cài đặt REST Client extension
code --install-extension humao.rest-client
```

### Với Postman

1. **Import collection**: File > Import > Chọn `Postman_Collection.json`
2. **Cấu hình variables**:
   - `baseUrl`: http://localhost:5287/api
   - `authToken`: Token sau khi đăng nhập
3. **Chạy test**: Chọn request và click Send

### Với curl

```bash
# Test đăng ký
curl -X POST http://localhost:5287/api/Auth/dang-ky \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@dnu.edu.vn",
    "matKhau": "Test123!",
    "xacNhanMatKhau": "Test123!",
    "hoTen": "Nguyễn Văn Test"
  }'

# Test đăng nhập
curl -X POST http://localhost:5287/api/Auth/dang-nhap \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@dnu.edu.vn",
    "matKhau": "Test123!"
  }'

# Test lấy tài nguyên
curl -X GET http://localhost:5287/api/TaiNguyen
```

## 🔧 Cấu hình

### Environment Variables

```http
### Development
@baseUrl = http://localhost:5287/api
@authToken = your_auth_token_here

### Production
# @baseUrl = https://api.dnuresourcebooker.com/api
# @authToken = your_production_token_here
```

### Authentication

1. **Đăng ký tài khoản mới**
2. **Đăng nhập để lấy token**
3. **Sử dụng token trong header**:
   ```
   Authorization: Bearer YOUR_TOKEN_HERE
   ```

## 📋 Test Scenarios

### Scenario 1: User Registration Flow

```http
### 1. Đăng ký
POST {{baseUrl}}/Auth/dang-ky
Content-Type: application/json

{
  "email": "newuser@dnu.edu.vn",
  "matKhau": "Test123!",
  "xacNhanMatKhau": "Test123!",
  "hoTen": "Nguyễn Văn Mới"
}

### 2. Xác thực email
POST {{baseUrl}}/Auth/xac-thuc-email?email=newuser@dnu.edu.vn&maXacThuc=123456

### 3. Đăng nhập
POST {{baseUrl}}/Auth/dang-nhap
Content-Type: application/json

{
  "email": "newuser@dnu.edu.vn",
  "matKhau": "Test123!"
}
```

### Scenario 2: Booking Flow

```http
### 1. Lấy danh sách tài nguyên
GET {{baseUrl}}/TaiNguyen

### 2. Kiểm tra lịch khả dụng
POST {{baseUrl}}/DatCho/lich-kha-dung
Content-Type: application/json
Authorization: Bearer {{authToken}}

{
  "taiNguyenId": 1,
  "ngay": "2024-01-15"
}

### 3. Đặt chỗ
POST {{baseUrl}}/DatCho
Content-Type: application/json
Authorization: Bearer {{authToken}}

{
  "taiNguyenId": 1,
  "thoiGianBatDau": "2024-01-15T09:00:00",
  "thoiGianKetThuc": "2024-01-15T11:00:00",
  "mucDichSuDung": "Học nhóm"
}
```

## 🧪 Test Cases

### Authentication Tests

- ✅ Đăng ký với email hợp lệ
- ✅ Đăng ký với email đã tồn tại (400)
- ✅ Đăng nhập với thông tin đúng
- ✅ Đăng nhập với thông tin sai (400)
- ✅ Xác thực email
- ✅ Quên mật khẩu

### Resource Tests

- ✅ Lấy danh sách tài nguyên
- ✅ Lấy chi tiết tài nguyên
- ✅ Tìm kiếm tài nguyên
- ✅ Tạo tài nguyên mới (Admin)
- ✅ Cập nhật tài nguyên (Admin)
- ✅ Xóa tài nguyên (Admin)

### Booking Tests

- ✅ Lấy danh sách đặt chỗ
- ✅ Tạo đặt chỗ mới
- ✅ Cập nhật đặt chỗ
- ✅ Hủy đặt chỗ
- ✅ Duyệt đặt chỗ (Admin)
- ✅ Kiểm tra xung đột thời gian

### Error Tests

- ✅ Endpoint không tồn tại (404)
- ✅ Không có authorization (401)
- ✅ Invalid JSON (400)
- ✅ Server error (500)

## 📊 Expected Responses

### Success Response

```json
{
  "thanhCong": true,
  "thongBao": "Success message",
  "duLieu": { ... },
  "tongSo": 0,
  "trang": 1,
  "kichThuocTrang": 10
}
```

### Error Response

```json
{
  "thanhCong": false,
  "thongBao": "Error message",
  "duLieu": null,
  "maLoi": "ERROR_CODE"
}
```

## 🔍 Debugging

### Common Issues

1. **Connection refused**: Kiểm tra server có đang chạy không
2. **401 Unauthorized**: Kiểm tra token có hợp lệ không
3. **400 Bad Request**: Kiểm tra format JSON và validation
4. **404 Not Found**: Kiểm tra URL endpoint

### Logs

```bash
# Xem logs của API server
dotnet run --project BackEnd/DNUResourceBooker.API

# Xem logs chi tiết
dotnet run --project BackEnd/DNUResourceBooker.API --environment Development
```

## 📝 Tips

1. **Sử dụng variables**: Đặt token trong variables để tái sử dụng
2. **Save responses**: Lưu responses để so sánh
3. **Test scenarios**: Chạy theo scenarios để test end-to-end
4. **Environment switching**: Dễ dàng chuyển đổi giữa dev/prod
5. **Auto-completion**: VS Code REST Client có auto-completion

## 🎯 Best Practices

1. **Test từng endpoint riêng biệt** trước khi test scenarios
2. **Kiểm tra response status codes** và body
3. **Validate data** trong responses
4. **Test error cases** để đảm bảo error handling
5. **Sử dụng meaningful test data**
6. **Document test results** và issues

## 📞 Support

Nếu gặp vấn đề khi test:

1. Kiểm tra server có đang chạy không
2. Kiểm tra database connection
3. Xem logs của application
4. Kiểm tra configuration files
5. Liên hệ team development
