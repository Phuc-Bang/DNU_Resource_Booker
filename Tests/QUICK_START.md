# 🚀 Quick Start - Test API DNU Resource Booker

## 📋 Trạng thái hiện tại

- ✅ **Frontend**: Đang chạy trên http://localhost:5001
- ✅ **Backend**: Đang chạy trên http://localhost:5287
- ✅ **API**: Hoạt động bình thường

## 🧪 Cách test ngay

### 1. Với VS Code REST Client

```bash
# Cài đặt extension (nếu chưa có)
code --install-extension humao.rest-client

# Mở file test
code Tests/Test_Now.http

# Click "Send Request" trên từng request
```

### 2. Với PowerShell

```powershell
# Test nhanh với script
.\Tests\run-http-tests.ps1 -TestFile "Test_Now.http" -Verbose
```

### 3. Với curl

```bash
# Test lấy tài nguyên
curl http://localhost:5287/api/TaiNguyen

# Test lấy loại tài nguyên
curl http://localhost:5287/api/TaiNguyen/loai

# Test đăng ký
curl -X POST http://localhost:5287/api/Auth/dang-ky \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@dnu.edu.vn",
    "matKhau": "Test123!",
    "xacNhanMatKhau": "Test123!",
    "hoTen": "Nguyễn Văn Test"
  }'
```

## 📁 Files test có sẵn

1. **`Test_Now.http`** - Test ngay lập tức (khuyến nghị)
2. **`Quick_API_Tests.http`** - Test cơ bản
3. **`DNU_Resource_Booker_API_Tests.http`** - Test đầy đủ
4. **`Postman_Collection.json`** - Import vào Postman

## 🔧 Các endpoints chính

### Không cần authentication:

- `GET /api/TaiNguyen` - Lấy danh sách tài nguyên
- `GET /api/TaiNguyen/loai` - Lấy loại tài nguyên
- `POST /api/Auth/dang-ky` - Đăng ký
- `POST /api/Auth/dang-nhap` - Đăng nhập

### Cần authentication:

- `GET /api/NguoiDung/thong-tin` - Thông tin người dùng
- `GET /api/DatCho` - Danh sách đặt chỗ
- `POST /api/DatCho` - Tạo đặt chỗ mới

## 📊 Expected Response Format

### Success:

```json
{
  "thanhCong": true,
  "thongBao": "",
  "duLieu": [...],
  "loi": []
}
```

### Error:

```json
{
  "thanhCong": false,
  "thongBao": "Error message",
  "duLieu": null,
  "loi": [...]
}
```

## 🎯 Test Flow

1. **Test endpoints cơ bản** (không cần auth)
2. **Đăng ký tài khoản mới**
3. **Đăng nhập để lấy token**
4. **Test endpoints cần authentication**
5. **Test error cases**

## ⚠️ Troubleshooting

### Server không chạy:

```bash
# Khởi động Backend
cd BackEnd/DNUResourceBooker.API
dotnet run

# Khởi động Frontend
cd FrontEnd
dotnet run
```

### Port bị conflict:

- Backend: 5287 (HTTP), 7285 (HTTPS)
- Frontend: 5001 (HTTP), 7001 (HTTPS)

### Database connection:

- Kiểm tra connection string trong `appsettings.json`
- Chạy migrations: `dotnet ef database update`

## 📞 Hỗ trợ

Nếu gặp vấn đề:

1. Kiểm tra logs của server
2. Xem file `HTTP_TESTS_README.md` để biết thêm chi tiết
3. Kiểm tra database connection
4. Liên hệ team development
