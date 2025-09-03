# Hướng dẫn tài liệu hóa API (Swagger/OpenAPI)

## 1. Bật Swagger cho backend

- Đảm bảo đã cài gói Swashbuckle.AspNetCore:

```bash
dotnet add package Swashbuckle.AspNetCore
```

- Trong Program.cs, thêm:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ...

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## 2. Truy cập tài liệu API

- Chạy backend, truy cập: `http://localhost:5000/swagger` (hoặc port bạn cấu hình)
- Có thể thử trực tiếp các endpoint trên giao diện Swagger UI.

## 3. Khuyến nghị

- Ghi chú rõ ràng cho các endpoint, model, request/response bằng XML comment hoặc attribute.
- Sử dụng tag `[ProducesResponseType]`, `[Consumes]` để mô tả rõ hơn.
- Có thể xuất file swagger.json để dùng với Postman, các tool khác.

## 4. Tham khảo

- [Microsoft Docs: Swashbuckle/Swagger](https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle)
