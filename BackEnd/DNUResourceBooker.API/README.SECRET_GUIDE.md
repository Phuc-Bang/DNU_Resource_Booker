# Hướng dẫn bảo mật cấu hình nhạy cảm cho DNUResourceBooker.API

## 1. Không lưu secret key, mật khẩu email trong appsettings.json

- Các trường nhạy cảm như `JwtSettings:SecretKey`, `EmailSettings:SmtpPassword`, `EmailSettings:SmtpUsername` KHÔNG nên lưu trực tiếp trong appsettings.json hoặc appsettings.Development.json.

## 2. Sử dụng User Secrets (phát triển local)

### Thiết lập user-secrets cho project:

```bash
cd DNU_Resource_Booker/BackEnd/DNUResourceBooker.API
# Khởi tạo user-secrets nếu chưa có
 dotnet user-secrets init

# Thêm secret key
 dotnet user-secrets set "JwtSettings:SecretKey" "your-very-secret-key"
# Thêm email password
 dotnet user-secrets set "EmailSettings:SmtpPassword" "your-email-password"
# Thêm email username
 dotnet user-secrets set "EmailSettings:SmtpUsername" "your-email-username"
```

## 3. Sử dụng biến môi trường (production)

- Thiết lập biến môi trường trên server/CI/CD:
  - `JwtSettings__SecretKey`
  - `EmailSettings__SmtpPassword`
  - `EmailSettings__SmtpUsername`

## 4. Cập nhật appsettings.json

- Để các trường nhạy cảm rỗng hoặc placeholder:

```json
"JwtSettings": {
  "SecretKey": "",
  ...
},
"EmailSettings": {
  ...
  "SmtpPassword": "",
  "SmtpUsername": ""
}
```

## 5. Đọc secret từ cấu hình trong code (không hardcode)

- Luôn sử dụng `IConfiguration` để lấy giá trị secret.

## 6. Tài liệu tham khảo

- [Microsoft Docs: Safe storage of app secrets in development in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [Microsoft Docs: Configuration in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/)
