using DNUResourceBooker.Web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Khởi tạo Serilog từ appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Cau hinh JWT va Cookie
var jwtSecretKey = builder.Configuration["JwtSettings:SecretKey"];
if (string.IsNullOrEmpty(jwtSecretKey))
{
    throw new InvalidOperationException("JWT SecretKey is not configured");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new System.Text.UTF8Encoding().GetBytes(jwtSecretKey) is byte[] key ? new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key) : null
    };
});

// Đăng ký LoggingHandler trước
builder.Services.AddTransient<LoggingHandler>();

var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];
if (!string.IsNullOrEmpty(apiBaseUrl))
{
    builder.Services.AddHttpClient<IAuthService, AuthService>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    }).AddHttpMessageHandler<LoggingHandler>();

    builder.Services.AddHttpClient<IDatChoService, DatChoService>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    }).AddHttpMessageHandler<LoggingHandler>();

    builder.Services.AddHttpClient<ITaiNguyenService, TaiNguyenService>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    }).AddHttpMessageHandler<LoggingHandler>();

    builder.Services.AddHttpClient<INguoiDungService, NguoiDungService>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    }).AddHttpMessageHandler<LoggingHandler>();
}
else
{
    builder.Services.AddHttpClient<IAuthService, AuthService>().AddHttpMessageHandler<LoggingHandler>();
    builder.Services.AddHttpClient<IDatChoService, DatChoService>().AddHttpMessageHandler<LoggingHandler>();
    builder.Services.AddHttpClient<ITaiNguyenService, TaiNguyenService>().AddHttpMessageHandler<LoggingHandler>();
    builder.Services.AddHttpClient<INguoiDungService, NguoiDungService>().AddHttpMessageHandler<LoggingHandler>();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add Session middleware
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Đảm bảo flush log khi ứng dụng dừng
Log.CloseAndFlush(); 