# Hệ thống Token Tự động - DNU Resource Booker

## Tổng quan

Hệ thống đã được cập nhật để tự động lấy và quản lý JWT token trong tất cả các service. Thay vì phải lặp lại code lấy token từ session trong mỗi method, giờ đây chỉ cần gọi helper method `SetAuthorizationHeader()`.

## Cách hoạt động

### 1. Helper Method `SetAuthorizationHeader()`

Mỗi service đều có một helper method private:

```csharp
private bool SetAuthorizationHeader()
{
    var httpContext = _httpContextAccessor.HttpContext;
    var token = httpContext?.Session.GetString("JWTToken");
    if (string.IsNullOrEmpty(token))
        return false;

    _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    return true;
}
```

### 2. Sử dụng trong các method

Thay vì code cũ:

```csharp
// Code cũ - lặp lại nhiều lần
var httpContext = _httpContextAccessor.HttpContext;
var token = httpContext?.Session.GetString("JWTToken");
if (string.IsNullOrEmpty(token))
    return false;

_httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
```

Giờ đây chỉ cần:

```csharp
// Code mới - đơn giản và tự động
if (!SetAuthorizationHeader())
    return false;
```

## Các Service đã được cập nhật

### 1. AuthService

- `DoiMatKhauAsync()` - Đổi mật khẩu
- `LayThongTinNguoiDungAsync()` - Lấy thông tin người dùng

### 2. DatChoService

- `LayDanhSachDatChoAsync()` - Lấy danh sách đặt chỗ
- `LayDatChoGanDayAsync()` - Lấy đặt chỗ gần đây
- `LayDatChoTheoIdAsync()` - Lấy đặt chỗ theo ID
- `TaoDatChoAsync()` - Tạo đặt chỗ mới
- `HuyDatChoAsync()` - Hủy đặt chỗ
- `LayLichSuDatChoAsync()` - Lấy lịch sử đặt chỗ
- `LayDanhSachDatChoAsync(string nguoiDungId, int page)` - Lấy danh sách theo người dùng
- `HuyDatChoAsync(int id, string nguoiDungId)` - Hủy đặt chỗ theo người dùng
- `LayLichSuDatChoAsync(string nguoiDungId, int page)` - Lấy lịch sử theo người dùng
- `LayTatCaDatChoAsync()` - Lấy tất cả đặt chỗ (admin)
- `DuyetDatChoAsync()` - Duyệt đặt chỗ (admin)
- `LayLichKhaDungAsync()` - Lấy lịch khả dụng
- `LayLichThangAsync()` - Lấy lịch theo tháng

### 3. TaiNguyenService

- `KiemTraTaiNguyenKhaDungAsync()` - Kiểm tra tài nguyên khả dụng
- `ThemTaiNguyenAsync()` - Thêm tài nguyên (admin)
- `CapNhatTaiNguyenAsync()` - Cập nhật tài nguyên (admin)
- `XoaTaiNguyenAsync()` - Xóa tài nguyên (admin)

### 4. NguoiDungService

- `LayThongTinNguoiDungAsync()` - Lấy thông tin người dùng
- `CapNhatThongTinAsync()` - Cập nhật thông tin
- `DoiMatKhauAsync()` - Đổi mật khẩu
- `CapNhatThongTinAsync(string nguoiDungId, NguoiDungModel model)` - Cập nhật theo ID
- `DoiMatKhauAsync(string nguoiDungId, DoiMatKhauModel model)` - Đổi mật khẩu theo ID
- `LayLichSuHoatDongAsync()` - Lấy lịch sử hoạt động
- `GuiEmailXacThucAsync()` - Gửi email xác thực
- `XacThucEmailAsync()` - Xác thực email

## Lợi ích

1. **Giảm code trùng lặp**: Không cần lặp lại code lấy token trong mỗi method
2. **Dễ bảo trì**: Chỉ cần sửa logic lấy token ở một nơi
3. **Nhất quán**: Tất cả các service đều sử dụng cùng một cách xử lý token
4. **Tự động**: Token được lấy tự động từ session mà không cần can thiệp thủ công

## Cách thêm vào service mới

Khi tạo service mới cần authentication:

1. Thêm dependency `IHttpContextAccessor` vào constructor
2. Thêm helper method `SetAuthorizationHeader()`
3. Gọi `SetAuthorizationHeader()` ở đầu các method cần authentication

```csharp
public class NewService : INewService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public NewService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private bool SetAuthorizationHeader()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var token = httpContext?.Session.GetString("JWTToken");
        if (string.IsNullOrEmpty(token))
            return false;

        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return true;
    }

    public async Task<bool> SomeMethodAsync()
    {
        try
        {
            if (!SetAuthorizationHeader())
                return false;

            // Logic của method
            return true;
        }
        catch
        {
            return false;
        }
    }
}
```

## Lưu ý

- Token được lưu trong session với key "JWTToken"
- Nếu token không tồn tại hoặc rỗng, method sẽ trả về `false` hoặc `null` tùy theo kiểu trả về
- Tất cả các method đều có try-catch để xử lý lỗi gracefully
