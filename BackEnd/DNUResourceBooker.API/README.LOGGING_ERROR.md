# Hướng dẫn Logging & Error Handling cho DNUResourceBooker.API

## 1. Logging chuẩn ASP.NET Core

- Đã cấu hình logging mặc định trong appsettings.json:

```json
"Logging": {
  "LogLevel": {
    "Default": "Information",
    "Microsoft.AspNetCore": "Warning"
  }
}
```

- Có thể thay đổi mức log (Trace, Debug, Information, Warning, Error, Critical) theo nhu cầu.

## 2. Middleware xử lý exception toàn cục

- Thêm middleware vào Program.cs để bắt và log mọi exception:

```csharp
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var error = context.Features.Get<IExceptionHandlerFeature>();
        if (error != null)
        {
            // Log lỗi
            var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(error.Error, "Unhandled exception");
            await context.Response.WriteAsync($"{{\"error\":\"{error.Error.Message}\"}} ");
        }
    });
});
```

- Đảm bảo middleware này nằm trước các middleware khác (UseRouting, UseAuthorization).

## 3. Đề xuất dùng Serilog (nâng cao)

- Cài đặt Serilog để log ra file, console, hoặc các hệ thống log khác:

```bash
dotnet add package Serilog.AspNetCore
```

- Thêm vào Program.cs:

```csharp
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
```

- Tham khảo: [Serilog ASP.NET Core](https://github.com/serilog/serilog-aspnetcore)

## 4. Tham khảo

- [Microsoft Docs: Logging in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/)
- [Microsoft Docs: Error handling in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling)
