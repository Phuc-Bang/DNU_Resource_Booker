# Hướng dẫn Migration & Sinh Script SQL cho DNUResourceBooker.API

## 1. Tạo migration mới

```bash
cd DNU_Resource_Booker/BackEnd/DNUResourceBooker.API
# Tạo migration mới
 dotnet ef migrations add TenMigrationMoi
```

## 2. Xuất script SQL từ migration

```bash
# Xuất script SQL cho toàn bộ migration
 dotnet ef migrations script -o ../../Database/Migrations/AllMigrations.sql
# Xuất script SQL cho migration cụ thể
 dotnet ef migrations script TenMigrationCu TenMigrationMoi -o ../../Database/Migrations/DeltaMigration.sql
```

## 3. Lưu ý

- Nên commit các file migration (C#) vào source code.
- Nên lưu script SQL vào thư mục `Database/Migrations` để tiện triển khai production/manual.
- Đảm bảo connection string đúng khi chạy lệnh.

## 4. Tham khảo

- [Microsoft Docs: Migrations EF Core](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Microsoft Docs: dotnet ef migrations script](https://learn.microsoft.com/en-us/ef/core/cli/dotnet#dotnet-ef-migrations-script)
